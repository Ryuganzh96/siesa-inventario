using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Dominio.Documentos;

/// <summary>
/// Línea de un documento de inventario: un producto, una cantidad y un valor unitario.
/// </summary>
public abstract class LineaDocumento : EntidadBase
{
    public int ProductoId { get; private set; }
    public Producto? Producto { get; private set; }
    public decimal Cantidad { get; private set; }

    /// <summary>Valor por unidad que se negocia en el documento (costo en compras, precio en ventas).</summary>
    public abstract decimal ValorUnitario { get; }

    public decimal Subtotal => Redondeo.Valor(Cantidad * ValorUnitario);

    protected LineaDocumento() { }

    protected LineaDocumento(int productoId, decimal cantidad)
    {
        if (productoId <= 0)
            throw new ExcepcionDominio("Cada línea debe indicar un producto.");

        ProductoId = productoId;
        Cantidad = Guardas.Positivo(cantidad, "cantidad");
    }
}
