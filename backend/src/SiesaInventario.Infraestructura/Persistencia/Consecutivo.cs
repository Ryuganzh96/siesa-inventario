namespace SiesaInventario.Infraestructura.Persistencia;

/// <summary>
/// Último número usado por tipo de documento. Es un detalle de persistencia (no de dominio):
/// se incrementa con UPDATE … RETURNING dentro de la transacción de confirmación.
/// </summary>
public sealed class Consecutivo
{
    public string Tipo { get; set; } = string.Empty;
    public int UltimoNumero { get; set; }
}
