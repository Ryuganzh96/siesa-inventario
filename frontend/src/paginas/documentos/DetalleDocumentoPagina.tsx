import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState, type ReactNode } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { documentosApi, type TipoDocumento } from '../../api/inventarioApi'
import { Cargando, Encabezado, EtiquetaEstado, MensajeError } from '../../componentes/Comunes'
import { formatoFecha, formatoMoneda, formatoNumero } from '../../utilidades/formato'
import { configuracionDocumentos } from './configuracion'

type Accion = 'confirmar' | 'anular' | 'eliminar'

const textosConfirmacion: Record<Accion, string> = {
  confirmar: 'Al confirmar se asigna el consecutivo y se mueve el inventario. Después no podrá editarse.',
  anular: 'Al anular se generan movimientos que revierten el inventario. Esta acción no se puede deshacer.',
  eliminar: 'El borrador se eliminará definitivamente.',
}

export function DetalleDocumentoPagina({ tipo }: { tipo: TipoDocumento }) {
  const config = configuracionDocumentos[tipo]
  const id = Number(useParams().id)
  const navegar = useNavigate()
  const clienteQuery = useQueryClient()
  const [pendiente, setPendiente] = useState<Accion | null>(null)

  const documento = useQuery({ queryKey: [tipo, 'detalle', id], queryFn: () => documentosApi.obtener(tipo, id) })

  const ejecutar = useMutation({
    mutationFn: async (accion: Accion) => {
      if (accion === 'eliminar') return documentosApi.eliminar(tipo, id)
      return accion === 'confirmar' ? documentosApi.confirmar(tipo, id) : documentosApi.anular(tipo, id)
    },
    onSuccess: async (_, accion) => {
      setPendiente(null)
      // Cambió el inventario: se refrescan documentos, productos y resumen.
      await clienteQuery.invalidateQueries()
      if (accion === 'eliminar') navegar(`/${tipo}`)
    },
    onError: () => setPendiente(null),
  })

  if (documento.isLoading) return <Cargando />
  if (!documento.data) return <MensajeError error={documento.error} />
  const d = documento.data

  return (
    <>
      <Encabezado titulo={`${config.singular[0].toUpperCase()}${config.singular.slice(1)} ${d.numero ?? `borrador #${d.id}`}`}>
        {d.estado === 'Borrador' && (
          <>
            <Link className="boton secundario" to={`/${tipo}/${d.id}/editar`}>Editar</Link>
            <button className="secundario" onClick={() => setPendiente('eliminar')}>Eliminar</button>
            <button onClick={() => setPendiente('confirmar')}>Confirmar</button>
          </>
        )}
        {d.estado === 'Confirmado' && (
          <button className="peligro" onClick={() => setPendiente('anular')}>Anular</button>
        )}
      </Encabezado>

      {pendiente && (
        <div className="panel confirmacion">
          <p>{textosConfirmacion[pendiente]}</p>
          <div className="acciones">
            <button className={pendiente === 'confirmar' ? '' : 'peligro'} disabled={ejecutar.isPending}
              onClick={() => ejecutar.mutate(pendiente)}>
              Sí, {pendiente}
            </button>
            <button className="secundario" onClick={() => setPendiente(null)}>Cancelar</button>
          </div>
        </div>
      )}
      <MensajeError error={ejecutar.error} />

      <section className="panel datos">
        <Dato etiqueta="Estado"><EtiquetaEstado estado={d.estado} /></Dato>
        <Dato etiqueta={config.etiquetaTercero}>{d.terceroNombre}</Dato>
        <Dato etiqueta="Creada">{formatoFecha(d.fechaCreacion)}</Dato>
        <Dato etiqueta="Confirmada">{formatoFecha(d.fechaConfirmacion)}</Dato>
        {d.fechaAnulacion && <Dato etiqueta="Anulada">{formatoFecha(d.fechaAnulacion)}</Dato>}
        <Dato etiqueta="Total">{formatoMoneda(d.total)}</Dato>
        {d.utilidad !== null && <Dato etiqueta="Utilidad">{formatoMoneda(d.utilidad)}</Dato>}
        {d.observaciones && <Dato etiqueta="Observaciones">{d.observaciones}</Dato>}
      </section>

      <div className="tabla-contenedor">
        <table>
          <thead>
            <tr>
              <th>Producto</th>
              <th className="num">Cantidad</th>
              <th className="num">{config.etiquetaValor}</th>
              {tipo === 'ventas' && <th className="num">Costo unitario</th>}
              <th className="num">Subtotal</th>
            </tr>
          </thead>
          <tbody>
            {d.lineas.map((l) => (
              <tr key={l.id}>
                <td><Link to={`/productos/${l.productoId}/kardex`}>{l.productoCodigo}</Link> — {l.productoNombre}</td>
                <td className="num">{formatoNumero(l.cantidad)}</td>
                <td className="num">{formatoMoneda(l.valorUnitario)}</td>
                {tipo === 'ventas' && <td className="num">{l.costoUnitario === null ? '—' : formatoMoneda(l.costoUnitario)}</td>}
                <td className="num">{formatoMoneda(l.subtotal)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <p><Link to={`/${tipo}`}>← Volver a {config.titulo.toLowerCase()}</Link></p>
    </>
  )
}

function Dato({ etiqueta, children }: { etiqueta: string; children: ReactNode }) {
  return (
    <div className="dato">
      <span className="texto-suave">{etiqueta}</span>
      <span>{children}</span>
    </div>
  )
}
