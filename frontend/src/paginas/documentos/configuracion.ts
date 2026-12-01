import type { TipoDocumento } from '../../api/inventarioApi'
import type { RolTercero } from '../../api/tipos'

/** Lo único que cambia entre compras y ventas en la interfaz. */
export interface ConfiguracionDocumento {
  titulo: string
  singular: string
  rolTercero: RolTercero
  etiquetaTercero: string
  etiquetaValor: string
}

export const configuracionDocumentos: Record<TipoDocumento, ConfiguracionDocumento> = {
  compras: {
    titulo: 'Compras',
    singular: 'compra',
    rolTercero: 'Proveedor',
    etiquetaTercero: 'Proveedor',
    etiquetaValor: 'Costo unitario',
  },
  ventas: {
    titulo: 'Ventas',
    singular: 'venta',
    rolTercero: 'Cliente',
    etiquetaTercero: 'Cliente',
    etiquetaValor: 'Precio unitario',
  },
}
