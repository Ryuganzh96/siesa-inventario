import { NavLink, Outlet } from 'react-router-dom'

const enlaces = [
  { ruta: '/', texto: 'Inicio' },
  { ruta: '/productos', texto: 'Productos' },
  { ruta: '/terceros', texto: 'Terceros' },
  { ruta: '/compras', texto: 'Compras' },
  { ruta: '/ventas', texto: 'Ventas' },
]

export function Layout() {
  return (
    <div className="aplicacion">
      <header className="barra">
        <span className="marca">Inventario</span>
        <nav>
          {enlaces.map((e) => (
            <NavLink key={e.ruta} to={e.ruta} end={e.ruta === '/'}>
              {e.texto}
            </NavLink>
          ))}
        </nav>
      </header>
      <main className="contenido">
        <Outlet />
      </main>
    </div>
  )
}
