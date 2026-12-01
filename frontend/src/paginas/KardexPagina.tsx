import { useQuery } from '@tanstack/react-query'
import { Link, useParams } from 'react-router-dom'
import { productosApi } from '../api/inventarioApi'
import type { MovimientoKardex, TipoMovimiento } from '../api/tipos'
import { Cargando, Encabezado, MensajeError, Vacio } from '../componentes/Comunes'
import { formatoFecha, formatoMoneda, formatoNumero } from '../utilidades/formato'

const nombresMovimiento: Record<TipoMovimiento, string> = {
  EntradaCompra: 'Entrada por compra',
  AnulacionCompra: 'Anulación de compra',
  SalidaVenta: 'Salida por venta',
  AnulacionVenta: 'Anulación de venta',
}

const enlaceDocumento = (m: MovimientoKardex) =>
  m.compraId ? `/compras/${m.compraId}` : `/ventas/${m.ventaId}`

export function KardexPagina() {
  const id = Number(useParams().id)
  const { data, error, isLoading } = useQuery({ queryKey: ['kardex', id], queryFn: () => productosApi.kardex(id) })

  if (isLoading) return <Cargando />
  if (!data) return <MensajeError error={error} />
  const { producto, movimientos } = data

  return (
    <>
      <Encabezado titulo={`Kardex ${producto.codigo} — ${producto.nombre}`} />
      <section className="panel datos">
        <div className="dato"><span className="texto-suave">Existencia</span><span>{formatoNumero(producto.existencia)} {producto.unidadMedida}</span></div>
        <div className="dato"><span className="texto-suave">Costo promedio</span><span>{formatoMoneda(producto.costoPromedio)}</span></div>
        <div className="dato"><span className="texto-suave">Valor inventario</span><span>{formatoMoneda(producto.valorInventario)}</span></div>
      </section>

      {movimientos.length === 0 ? (
        <Vacio>El producto aún no tiene movimientos.</Vacio>
      ) : (
        <div className="tabla-contenedor">
          <table>
            <thead>
              <tr>
                <th>Fecha</th>
                <th>Movimiento</th>
                <th>Documento</th>
                <th className="num">Entrada</th>
                <th className="num">Salida</th>
                <th className="num">Costo unitario</th>
                <th className="num">Saldo</th>
                <th className="num">Costo promedio</th>
              </tr>
            </thead>
            <tbody>
              {movimientos.map((m) => (
                <tr key={m.id}>
                  <td>{formatoFecha(m.fecha)}</td>
                  <td>{nombresMovimiento[m.tipo]}</td>
                  <td><Link to={enlaceDocumento(m)}>{m.documento}</Link></td>
                  <td className="num">{m.entrada ? formatoNumero(m.entrada) : ''}</td>
                  <td className="num">{m.salida ? formatoNumero(m.salida) : ''}</td>
                  <td className="num">{formatoMoneda(m.costoUnitario)}</td>
                  <td className="num"><strong>{formatoNumero(m.saldoCantidad)}</strong></td>
                  <td className="num">{formatoMoneda(m.costoPromedio)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      <p><Link to="/productos">← Volver a productos</Link></p>
    </>
  )
}
