import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { Link } from 'react-router-dom'
import { documentosApi, type TipoDocumento } from '../../api/inventarioApi'
import type { EstadoDocumento } from '../../api/tipos'
import { Cargando, Encabezado, EtiquetaEstado, MensajeError, Vacio } from '../../componentes/Comunes'
import { formatoFecha, formatoMoneda } from '../../utilidades/formato'
import { configuracionDocumentos } from './configuracion'

const estados: EstadoDocumento[] = ['Borrador', 'Confirmado', 'Anulado']

export function ListaDocumentosPagina({ tipo }: { tipo: TipoDocumento }) {
  const config = configuracionDocumentos[tipo]
  const [estado, setEstado] = useState<EstadoDocumento | ''>('')
  const documentos = useQuery({
    queryKey: [tipo, estado],
    queryFn: () => documentosApi.listar(tipo, estado || undefined),
  })

  return (
    <>
      <Encabezado titulo={config.titulo}>
        <select value={estado} onChange={(e) => setEstado(e.target.value as EstadoDocumento | '')}>
          <option value="">Todos los estados</option>
          {estados.map((e) => (
            <option key={e} value={e}>{e}</option>
          ))}
        </select>
        <Link className="boton" to={`/${tipo}/nueva`}>Nueva {config.singular}</Link>
      </Encabezado>

      <MensajeError error={documentos.error} />
      {documentos.isLoading && <Cargando />}
      {documentos.data?.length === 0 && <Vacio>No hay {config.titulo.toLowerCase()} registradas.</Vacio>}
      {!!documentos.data?.length && (
        <div className="tabla-contenedor">
          <table>
            <thead>
              <tr>
                <th>Número</th>
                <th>{config.etiquetaTercero}</th>
                <th>Estado</th>
                <th>Creada</th>
                <th>Confirmada</th>
                <th className="num">Total</th>
              </tr>
            </thead>
            <tbody>
              {documentos.data.map((d) => (
                <tr key={d.id}>
                  <td><Link to={`/${tipo}/${d.id}`}>{d.numero ?? `Borrador #${d.id}`}</Link></td>
                  <td>{d.terceroNombre}</td>
                  <td><EtiquetaEstado estado={d.estado} /></td>
                  <td>{formatoFecha(d.fechaCreacion)}</td>
                  <td>{formatoFecha(d.fechaConfirmacion)}</td>
                  <td className="num">{formatoMoneda(d.total)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}
