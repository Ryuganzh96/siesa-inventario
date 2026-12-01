import { http } from './clienteHttp'
import type {
  Documento,
  DocumentoResumen,
  EstadoDocumento,
  GuardarDocumento,
  GuardarProducto,
  GuardarTercero,
  Kardex,
  Producto,
  ResumenInventario,
  RolTercero,
  Tercero,
} from './tipos'

/** Recurso REST de cada tipo de documento. */
export type TipoDocumento = 'compras' | 'ventas'

const consulta = (parametros: Record<string, string | boolean | undefined>) => {
  const valores = Object.entries(parametros).filter(([, v]) => v !== undefined && v !== '')
  return valores.length ? `?${new URLSearchParams(valores.map(([k, v]) => [k, String(v)]))}` : ''
}

export const productosApi = {
  listar: (buscar?: string, soloActivos?: boolean) =>
    http.get<Producto[]>(`/productos${consulta({ buscar, soloActivos })}`),
  crear: (datos: GuardarProducto) => http.post<Producto>('/productos', datos),
  actualizar: (id: number, datos: Omit<GuardarProducto, 'codigo'>) => http.put<Producto>(`/productos/${id}`, datos),
  cambiarEstado: (id: number, activo: boolean) =>
    http.post<Producto>(`/productos/${id}/${activo ? 'activar' : 'inactivar'}`),
  kardex: (id: number) => http.get<Kardex>(`/productos/${id}/kardex`),
}

export const tercerosApi = {
  listar: (rol?: RolTercero, buscar?: string) => http.get<Tercero[]>(`/terceros${consulta({ rol, buscar })}`),
  crear: (datos: GuardarTercero) => http.post<Tercero>('/terceros', datos),
  actualizar: (id: number, datos: GuardarTercero) => http.put<Tercero>(`/terceros/${id}`, datos),
}

export const documentosApi = {
  listar: (tipo: TipoDocumento, estado?: EstadoDocumento) =>
    http.get<DocumentoResumen[]>(`/${tipo}${consulta({ estado })}`),
  obtener: (tipo: TipoDocumento, id: number) => http.get<Documento>(`/${tipo}/${id}`),
  crear: (tipo: TipoDocumento, datos: GuardarDocumento) => http.post<Documento>(`/${tipo}`, datos),
  actualizar: (tipo: TipoDocumento, id: number, datos: GuardarDocumento) =>
    http.put<Documento>(`/${tipo}/${id}`, datos),
  eliminar: (tipo: TipoDocumento, id: number) => http.delete(`/${tipo}/${id}`),
  confirmar: (tipo: TipoDocumento, id: number) => http.post<Documento>(`/${tipo}/${id}/confirmar`),
  anular: (tipo: TipoDocumento, id: number) => http.post<Documento>(`/${tipo}/${id}/anular`),
}

export const inventarioApi = {
  resumen: () => http.get<ResumenInventario>('/inventario/resumen'),
}
