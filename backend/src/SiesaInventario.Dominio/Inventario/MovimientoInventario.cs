using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Dominio.Inventario;

/// <summary>
/// Registro inmutable del kardex. Guarda el saldo y el costo promedio resultantes para que el
/// kardex se consulte sin recalcular. Solo lo crean los documentos de inventario.
/// </summary>
public sealed class MovimientoInventario
{
    public long Id { get; private set; }
    public int ProductoId { get; private set; }
    public Producto? Producto { get; private set; }
    public TipoMovimiento Tipo { get; private set; }
    public int? CompraId { get; private set; }
    public int? VentaId { get; private set; }
    public DateTime Fecha { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal CostoUnitario { get; private set; }
    public decimal SaldoCantidad { get; private set; }
    public decimal CostoPromedioResultante { get; private set; }

    private MovimientoInventario() { }

    /// <summary>Crea el movimiento a partir del estado del producto ya actualizado.</summary>
    internal static MovimientoInventario Registrar(Producto producto, TipoMovimiento tipo, decimal cantidad,
        decimal costoUnitario, DateTime fecha) => new()
    {
        ProductoId = producto.Id,
        Producto = producto,
        Tipo = tipo,
        Fecha = fecha,
        Cantidad = cantidad,
        CostoUnitario = costoUnitario,
        SaldoCantidad = producto.Existencia,
        CostoPromedioResultante = producto.CostoPromedio
    };
}
