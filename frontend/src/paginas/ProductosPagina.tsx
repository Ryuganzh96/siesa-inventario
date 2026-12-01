import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { productosApi } from '../api/inventarioApi'
import type { GuardarProducto, Producto } from '../api/tipos'
import { Cargando, Encabezado, MensajeError, Vacio } from '../componentes/Comunes'
import { formatoMoneda, formatoNumero } from '../utilidades/formato'

const productoVacio: GuardarProducto = { codigo: '', nombre: '', unidadMedida: 'UND', precioVenta: 0, stockMinimo: 0 }

export function ProductosPagina() {
  const clienteQuery = useQueryClient()
  const [buscar, setBuscar] = useState('')
  const [editando, setEditando] = useState<Producto | 'nuevo' | null>(null)

  const productos = useQuery({ queryKey: ['productos', buscar], queryFn: () => productosApi.listar(buscar) })

  const cambiarEstado = useMutation({
    mutationFn: (p: Producto) => productosApi.cambiarEstado(p.id, !p.activo),
    onSuccess: () => clienteQuery.invalidateQueries({ queryKey: ['productos'] }),
  })

  return (
    <>
      <Encabezado titulo="Productos">
        <input placeholder="Buscar por código o nombre" value={buscar} onChange={(e) => setBuscar(e.target.value)} />
        <button onClick={() => setEditando('nuevo')}>Nuevo producto</button>
      </Encabezado>

      {editando && (
        <FormularioProducto
          key={editando === 'nuevo' ? 'nuevo' : editando.id}
          producto={editando === 'nuevo' ? null : editando}
          alTerminar={() => setEditando(null)}
        />
      )}

      <MensajeError error={productos.error ?? cambiarEstado.error} />
      {productos.isLoading && <Cargando />}
      {productos.data?.length === 0 && <Vacio>No hay productos registrados.</Vacio>}
      {!!productos.data?.length && (
        <div className="tabla-contenedor">
          <table>
            <thead>
              <tr>
                <th>Código</th>
                <th>Nombre</th>
                <th>Unidad</th>
                <th className="num">Precio venta</th>
                <th className="num">Existencia</th>
                <th className="num">Costo promedio</th>
                <th className="num">Valor inventario</th>
                <th>Estado</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {productos.data.map((p) => (
                <tr key={p.id} className={p.activo ? '' : 'inactivo'}>
                  <td>{p.codigo}</td>
                  <td>{p.nombre}</td>
                  <td>{p.unidadMedida}</td>
                  <td className="num">{formatoMoneda(p.precioVenta)}</td>
                  <td className={`num ${p.bajoStockMinimo ? 'alerta-texto' : ''}`} title={`Mínimo: ${p.stockMinimo}`}>
                    {formatoNumero(p.existencia)}
                  </td>
                  <td className="num">{formatoMoneda(p.costoPromedio)}</td>
                  <td className="num">{formatoMoneda(p.valorInventario)}</td>
                  <td>{p.activo ? 'Activo' : 'Inactivo'}</td>
                  <td className="acciones-fila">
                    <Link to={`/productos/${p.id}/kardex`}>Kardex</Link>
                    <button className="enlace" onClick={() => setEditando(p)}>Editar</button>
                    <button className="enlace" onClick={() => cambiarEstado.mutate(p)}>
                      {p.activo ? 'Inactivar' : 'Activar'}
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}

function FormularioProducto({ producto, alTerminar }: { producto: Producto | null; alTerminar: () => void }) {
  const clienteQuery = useQueryClient()
  const [datos, setDatos] = useState<GuardarProducto>(
    producto
      ? { codigo: producto.codigo, nombre: producto.nombre, unidadMedida: producto.unidadMedida, precioVenta: producto.precioVenta, stockMinimo: producto.stockMinimo }
      : productoVacio,
  )

  const guardar = useMutation({
    mutationFn: () => (producto ? productosApi.actualizar(producto.id, datos) : productosApi.crear(datos)),
    onSuccess: async () => {
      await clienteQuery.invalidateQueries({ queryKey: ['productos'] })
      alTerminar()
    },
  })

  const enviar = (e: FormEvent) => {
    e.preventDefault()
    guardar.mutate()
  }

  const campo = <K extends keyof GuardarProducto>(clave: K, valor: GuardarProducto[K]) =>
    setDatos((d) => ({ ...d, [clave]: valor }))

  return (
    <form className="panel formulario" onSubmit={enviar}>
      <h2>{producto ? `Editar ${producto.codigo}` : 'Nuevo producto'}</h2>
      <div className="rejilla">
        <label>
          Código
          <input required disabled={!!producto} value={datos.codigo} onChange={(e) => campo('codigo', e.target.value)} />
        </label>
        <label>
          Nombre
          <input required value={datos.nombre} onChange={(e) => campo('nombre', e.target.value)} />
        </label>
        <label>
          Unidad de medida
          <input required maxLength={10} value={datos.unidadMedida} onChange={(e) => campo('unidadMedida', e.target.value)} />
        </label>
        <label>
          Precio de venta
          <input type="number" min={0} step="0.01" value={datos.precioVenta}
            onChange={(e) => campo('precioVenta', Number(e.target.value))} />
        </label>
        <label>
          Stock mínimo
          <input type="number" min={0} step="0.01" value={datos.stockMinimo}
            onChange={(e) => campo('stockMinimo', Number(e.target.value))} />
        </label>
      </div>
      <MensajeError error={guardar.error} />
      <div className="acciones">
        <button type="submit" disabled={guardar.isPending}>Guardar</button>
        <button type="button" className="secundario" onClick={alTerminar}>Cancelar</button>
      </div>
      {!producto && <p className="texto-suave">La existencia y el costo inician en cero y solo cambian con compras y ventas.</p>}
    </form>
  )
}
