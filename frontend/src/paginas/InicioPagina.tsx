import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { inventarioApi } from '../api/inventarioApi'
import { Cargando, Encabezado, MensajeError, Vacio } from '../componentes/Comunes'
import { formatoMoneda, formatoNumero } from '../utilidades/formato'

export function InicioPagina() {
  const { data, error, isLoading } = useQuery({ queryKey: ['resumen'], queryFn: inventarioApi.resumen })

  return (
    <>
      <Encabezado titulo="Resumen del inventario" />
      <MensajeError error={error} />
      {isLoading && <Cargando />}
      {data && (
        <>
          <section className="tarjetas">
            <Tarjeta titulo="Valor del inventario" valor={formatoMoneda(data.valorInventario)} />
            <Tarjeta titulo="Productos activos" valor={formatoNumero(data.productosActivos)} />
            <Tarjeta titulo="Compras confirmadas" valor={formatoNumero(data.comprasConfirmadas)} />
            <Tarjeta
              titulo="Ventas confirmadas"
              valor={formatoNumero(data.ventasConfirmadas)}
              detalle={formatoMoneda(data.totalVentas)}
            />
          </section>

          <h2>Productos bajo stock mínimo</h2>
          {data.productosBajoStock.length === 0 ? (
            <Vacio>Todos los productos están por encima de su stock mínimo.</Vacio>
          ) : (
            <div className="tabla-contenedor">
              <table>
                <thead>
                  <tr>
                    <th>Código</th>
                    <th>Nombre</th>
                    <th className="num">Existencia</th>
                    <th className="num">Stock mínimo</th>
                    <th />
                  </tr>
                </thead>
                <tbody>
                  {data.productosBajoStock.map((p) => (
                    <tr key={p.id}>
                      <td>{p.codigo}</td>
                      <td>{p.nombre}</td>
                      <td className="num alerta-texto">{formatoNumero(p.existencia)}</td>
                      <td className="num">{formatoNumero(p.stockMinimo)}</td>
                      <td className="num">
                        <Link to={`/productos/${p.id}/kardex`}>Kardex</Link>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </>
      )}
    </>
  )
}

function Tarjeta({ titulo, valor, detalle }: { titulo: string; valor: string; detalle?: string }) {
  return (
    <div className="tarjeta">
      <span className="tarjeta-titulo">{titulo}</span>
      <strong className="tarjeta-valor">{valor}</strong>
      {detalle && <span className="texto-suave">{detalle}</span>}
    </div>
  )
}
