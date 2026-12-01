const moneda = new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP', maximumFractionDigits: 2 })
const numero = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 2 })
const fechaHora = new Intl.DateTimeFormat('es-CO', { dateStyle: 'short', timeStyle: 'short' })

export const formatoMoneda = (valor: number) => moneda.format(valor)
export const formatoNumero = (valor: number) => numero.format(valor)
export const formatoFecha = (valor: string | null) => (valor ? fechaHora.format(new Date(valor)) : '—')
