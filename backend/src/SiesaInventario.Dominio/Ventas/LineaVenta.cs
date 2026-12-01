using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Dominio.Ventas;

public sealed class LineaVenta : LineaDocumento
{
    public decimal PrecioUnitario { get; private set; }

    /// <summary>Costo promedio del producto al confirmar la venta. Nulo mientras es borrador.</summary>
    public decimal? CostoUnitario { get; private set; }

    public override decimal ValorUnitario => PrecioUnitario;

    public decimal? Utilidad => CostoUnitario is null ? null : Redondeo.Valor(Cantidad * (PrecioUnitario - CostoUnitario.Value));

    private LineaVenta() { }

    public LineaVenta(int productoId, decimal cantidad, decimal precioUnitario) : base(productoId, cantidad)
    {
        PrecioUnitario = Guardas.NoNegativo(precioUnitario, "precio unitario");
    }

    internal void FijarCosto(decimal costoUnitario) => CostoUnitario = costoUnitario;
}
