using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Dominio.Compras;

public sealed class LineaCompra : LineaDocumento
{
    public decimal CostoUnitario { get; private set; }

    public override decimal ValorUnitario => CostoUnitario;

    private LineaCompra() { }

    public LineaCompra(int productoId, decimal cantidad, decimal costoUnitario) : base(productoId, cantidad)
    {
        CostoUnitario = Guardas.NoNegativo(costoUnitario, "costo unitario");
    }
}
