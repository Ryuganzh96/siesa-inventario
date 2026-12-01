/** Error de la API con el mensaje legible que envía el backend (ProblemDetails). */
export class ErrorApi extends Error {
  readonly estado: number

  constructor(estado: number, mensaje: string) {
    super(mensaje)
    this.estado = estado
  }
}

interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

async function leerError(respuesta: Response): Promise<ErrorApi> {
  try {
    const problema = (await respuesta.json()) as ProblemDetails
    const validaciones = problema.errors ? Object.values(problema.errors).flat().join(' ') : ''
    return new ErrorApi(respuesta.status, problema.detail ?? (validaciones || problema.title || 'Error desconocido'))
  } catch {
    return new ErrorApi(respuesta.status, `Error ${respuesta.status}`)
  }
}

async function solicitar<T>(metodo: string, ruta: string, cuerpo?: unknown): Promise<T> {
  const respuesta = await fetch(`/api${ruta}`, {
    method: metodo,
    headers: cuerpo === undefined ? undefined : { 'Content-Type': 'application/json' },
    body: cuerpo === undefined ? undefined : JSON.stringify(cuerpo),
  })

  if (!respuesta.ok) throw await leerError(respuesta)
  return respuesta.status === 204 ? (undefined as T) : ((await respuesta.json()) as T)
}

export const http = {
  get: <T>(ruta: string) => solicitar<T>('GET', ruta),
  post: <T>(ruta: string, cuerpo?: unknown) => solicitar<T>('POST', ruta, cuerpo),
  put: <T>(ruta: string, cuerpo: unknown) => solicitar<T>('PUT', ruta, cuerpo),
  delete: (ruta: string) => solicitar<void>('DELETE', ruta),
}
