// Tipos que reflejan el contrato de la API (specs/001-inventario-compras-ventas/contracts/api.md).

export interface Producto {
  id: number
  codigo: string
  nombre: string
  unidadMedida: string
  precioVenta: number
  stockMinimo: number
  existencia: number
  costoPromedio: number
  valorInventario: number
  bajoStockMinimo: boolean
  activo: boolean
}

export interface GuardarProducto {
  codigo: string
  nombre: string
  unidadMedida: string
  precioVenta: number
  stockMinimo: number
}

export interface Tercero {
  id: number
  identificacion: string
  nombre: string
  correo: string | null
  telefono: string | null
  esCliente: boolean
  esProveedor: boolean
}

export type GuardarTercero = Omit<Tercero, 'id'>

export type RolTercero = 'Cliente' | 'Proveedor'

export type EstadoDocumento = 'Borrador' | 'Confirmado' | 'Anulado'

export type TipoMovimiento = 'EntradaCompra' | 'AnulacionCompra' | 'SalidaVenta' | 'AnulacionVenta'

export interface LineaDocumento {
  id: number
  productoId: number
  productoCodigo: string
  productoNombre: string
  cantidad: number
  valorUnitario: number
  costoUnitario: number | null
  subtotal: number
}

export interface Documento {
  id: number
  numero: string | null
  terceroId: number
  terceroNombre: string
  estado: EstadoDocumento
  fechaCreacion: string
  fechaConfirmacion: string | null
  fechaAnulacion: string | null
  observaciones: string | null
  total: number
  utilidad: number | null
  lineas: LineaDocumento[]
}

export type DocumentoResumen = Pick<
  Documento,
  'id' | 'numero' | 'terceroNombre' | 'estado' | 'fechaCreacion' | 'fechaConfirmacion' | 'total'
>

export interface GuardarDocumento {
  terceroId: number
  observaciones: string | null
  lineas: { productoId: number; cantidad: number; valorUnitario: number }[]
}

export interface MovimientoKardex {
  id: number
  fecha: string
  tipo: TipoMovimiento
  documento: string
  compraId: number | null
  ventaId: number | null
  entrada: number
  salida: number
  costoUnitario: number
  saldoCantidad: number
  costoPromedio: number
}

export interface Kardex {
  producto: Producto
  movimientos: MovimientoKardex[]
}

export interface ResumenInventario {
  productosActivos: number
  valorInventario: number
  comprasConfirmadas: number
  ventasConfirmadas: number
  totalVentas: number
  productosBajoStock: Producto[]
}
