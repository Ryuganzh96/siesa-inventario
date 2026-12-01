import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState, type FormEvent } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { documentosApi, productosApi, tercerosApi, type TipoDocumento } from '../../api/inventarioApi'
import type { Documento, GuardarDocumento, Producto } from '../../api/tipos'
import { Cargando, Encabezado, MensajeError } from '../../componentes/Comunes'
import { formatoMoneda, formatoNumero } from '../../utilidades/formato'
import { configuracionDocumentos } from './configuracion'

interface LineaFormulario {
  productoId: number
  cantidad: number
  valorUnitario: number
}

const lineaVacia: LineaFormulario = { productoId: 0, cantidad: 1, valorUnitario: 0 }

/** Crea un borrador o edita uno existente (ruta /:tipo/:id/editar). */
export function FormularioDocumentoPagina({ tipo }: { tipo: TipoDocumento }) {
  const { id } = useParams()
  const idDocumento = id ? Number(id) : null
  const existente = useQuery({
    queryKey: [tipo, 'detalle', idDocumento],
    queryFn: () => documentosApi.obtener(tipo, idDocumento!),
    enabled: idDocumento !== null,
  })

  if (idDocumento !== null && !existente.data) {
    return existente.error ? <MensajeError error={existente.error} /> : <Cargando />
  }
  return <Formulario tipo={tipo} documento={existente.data ?? null} />
}

function Formulario({ tipo, documento }: { tipo: TipoDocumento; documento: Documento | null }) {
  const config = configuracionDocumentos[tipo]
  const navegar = useNavigate()
  const clienteQuery = useQueryClient()

  const [terceroId, setTerceroId] = useState(documento?.terceroId ?? 0)
  const [observaciones, setObservaciones] = useState(documento?.observaciones ?? '')
  const [lineas, setLineas] = useState<LineaFormulario[]>(
    documento?.lineas.map((l) => ({ productoId: l.productoId, cantidad: l.cantidad, valorUnitario: l.valorUnitario })) ?? [lineaVacia],
  )

  const terceros = useQuery({ queryKey: ['terceros', config.rolTercero], queryFn: () => tercerosApi.listar(config.rolTercero) })
  const productos = useQuery({ queryKey: ['productos', 'activos'], queryFn: () => productosApi.listar(undefined, true) })
  const productoPorId = new Map((productos.data ?? []).map((p) => [p.id, p]))

  const guardar = useMutation({
    mutationFn: (datos: GuardarDocumento) =>
      documento ? documentosApi.actualizar(tipo, documento.id, datos) : documentosApi.crear(tipo, datos),
    onSuccess: async (guardado) => {
      await clienteQuery.invalidateQueries({ queryKey: [tipo] })
      navegar(`/${tipo}/${guardado.id}`)
    },
  })

  const cambiarLinea = (indice: number, cambios: Partial<LineaFormulario>) =>
    setLineas((actuales) => actuales.map((l, i) => (i === indice ? { ...l, ...cambios } : l)))

  /** Al elegir un producto en una venta se sugiere su precio de venta. */
  const elegirProducto = (indice: number, producto: Producto | undefined) =>
    cambiarLinea(indice, {
      productoId: producto?.id ?? 0,
      ...(tipo === 'ventas' && producto ? { valorUnitario: producto.precioVenta } : {}),
    })

  const total = lineas.reduce((suma, l) => suma + l.cantidad * l.valorUnitario, 0)

  const enviar = (e: FormEvent) => {
    e.preventDefault()
    guardar.mutate({ terceroId, observaciones: observaciones || null, lineas })
  }

  return (
    <>
      <Encabezado titulo={documento ? `Editar ${config.singular} #${documento.id}` : `Nueva ${config.singular}`} />
      <form className="panel formulario" onSubmit={enviar}>
        <div className="rejilla">
          <label>
            {config.etiquetaTercero}
            <select required value={terceroId} onChange={(e) => setTerceroId(Number(e.target.value))}>
              <option value={0} disabled>Seleccione…</option>
              {terceros.data?.map((t) => (
                <option key={t.id} value={t.id}>{t.nombre} ({t.identificacion})</option>
              ))}
            </select>
          </label>
          <label>
            Observaciones
            <input maxLength={500} value={observaciones} onChange={(e) => setObservaciones(e.target.value)} />
          </label>
        </div>

        <div className="tabla-contenedor">
          <table>
            <thead>
              <tr>
                <th>Producto</th>
                {tipo === 'ventas' && <th className="num">Disponible</th>}
                <th className="num">Cantidad</th>
                <th className="num">{config.etiquetaValor}</th>
                <th className="num">Subtotal</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {lineas.map((linea, i) => {
                const producto = productoPorId.get(linea.productoId)
                const excede = tipo === 'ventas' && producto && linea.cantidad > producto.existencia
                return (
                  <tr key={i}>
                    <td>
                      <select required value={linea.productoId}
                        onChange={(e) => elegirProducto(i, productoPorId.get(Number(e.target.value)))}>
                        <option value={0} disabled>Seleccione…</option>
                        {productos.data?.map((p) => (
                          <option key={p.id} value={p.id}>{p.codigo} — {p.nombre}</option>
                        ))}
                      </select>
                    </td>
                    {tipo === 'ventas' && (
                      <td className={`num ${excede ? 'alerta-texto' : ''}`}>
                        {producto ? formatoNumero(producto.existencia) : '—'}
                      </td>
                    )}
                    <td className="num">
                      <input type="number" min={0.01} step="0.01" required value={linea.cantidad}
                        onChange={(e) => cambiarLinea(i, { cantidad: Number(e.target.value) })} />
                    </td>
                    <td className="num">
                      <input type="number" min={0} step="0.01" required value={linea.valorUnitario}
                        onChange={(e) => cambiarLinea(i, { valorUnitario: Number(e.target.value) })} />
                    </td>
                    <td className="num">{formatoMoneda(linea.cantidad * linea.valorUnitario)}</td>
                    <td>
                      <button type="button" className="enlace" disabled={lineas.length === 1}
                        onClick={() => setLineas((ls) => ls.filter((_, j) => j !== i))}>
                        Quitar
                      </button>
                    </td>
                  </tr>
                )
              })}
            </tbody>
            <tfoot>
              <tr>
                <td colSpan={tipo === 'ventas' ? 4 : 3}>
                  <button type="button" className="secundario" onClick={() => setLineas((ls) => [...ls, lineaVacia])}>
                    Agregar línea
                  </button>
                </td>
                <td className="num"><strong>{formatoMoneda(total)}</strong></td>
                <td />
              </tr>
            </tfoot>
          </table>
        </div>

        <MensajeError error={guardar.error ?? terceros.error ?? productos.error} />
        <div className="acciones">
          <button type="submit" disabled={guardar.isPending}>Guardar borrador</button>
          <button type="button" className="secundario" onClick={() => navegar(-1)}>Cancelar</button>
        </div>
        <p className="texto-suave">
          El borrador no afecta el inventario. La existencia se valida y se mueve al confirmar.
        </p>
      </form>
    </>
  )
}
