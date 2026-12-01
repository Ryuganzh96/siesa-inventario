import { Route, Routes } from 'react-router-dom'
import type { TipoDocumento } from './api/inventarioApi'
import { Layout } from './componentes/Layout'
import { DetalleDocumentoPagina } from './paginas/documentos/DetalleDocumentoPagina'
import { FormularioDocumentoPagina } from './paginas/documentos/FormularioDocumentoPagina'
import { ListaDocumentosPagina } from './paginas/documentos/ListaDocumentosPagina'
import { InicioPagina } from './paginas/InicioPagina'
import { KardexPagina } from './paginas/KardexPagina'
import { ProductosPagina } from './paginas/ProductosPagina'
import { TercerosPagina } from './paginas/TercerosPagina'

const tiposDocumento: TipoDocumento[] = ['compras', 'ventas']

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<InicioPagina />} />
        <Route path="productos" element={<ProductosPagina />} />
        <Route path="productos/:id/kardex" element={<KardexPagina />} />
        <Route path="terceros" element={<TercerosPagina />} />
        {tiposDocumento.map((tipo) => (
          <Route key={tipo} path={tipo}>
            <Route index element={<ListaDocumentosPagina key={tipo} tipo={tipo} />} />
            <Route path="nueva" element={<FormularioDocumentoPagina key={tipo} tipo={tipo} />} />
            <Route path=":id" element={<DetalleDocumentoPagina key={tipo} tipo={tipo} />} />
            <Route path=":id/editar" element={<FormularioDocumentoPagina key={tipo} tipo={tipo} />} />
          </Route>
        ))}
        <Route path="*" element={<p>Página no encontrada.</p>} />
      </Route>
    </Routes>
  )
}
