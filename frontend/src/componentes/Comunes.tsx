import type { ReactNode } from 'react'
import type { EstadoDocumento } from '../api/tipos'

export function MensajeError({ error }: { error: unknown }) {
  if (!error) return null
  const mensaje = error instanceof Error ? error.message : 'Ocurrió un error inesperado.'
  return (
    <div className="alerta alerta-error" role="alert">
      {mensaje}
    </div>
  )
}

export function Cargando() {
  return <p className="texto-suave">Cargando…</p>
}

export function Vacio({ children }: { children: ReactNode }) {
  return <p className="texto-suave vacio">{children}</p>
}

export function EtiquetaEstado({ estado }: { estado: EstadoDocumento }) {
  return <span className={`etiqueta etiqueta-${estado.toLowerCase()}`}>{estado}</span>
}

export function Encabezado({ titulo, children }: { titulo: string; children?: ReactNode }) {
  return (
    <div className="encabezado">
      <h1>{titulo}</h1>
      <div className="acciones">{children}</div>
    </div>
  )
}
