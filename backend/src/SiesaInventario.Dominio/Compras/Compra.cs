using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Inventario;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Dominio.Compras;

/// <summary>
/// Compra a un proveedor. Al confirmarse ingresa la mercancía al costo de cada línea;
/// al anularse la retira al mismo costo.
/// </summary>
public sealed class Compra : DocumentoInventario<LineaCompra>
{
    protected override string NombreDocumento => "compra";

    private Compra() { }

    public Compra(int proveedorId, string? observaciones, IEnumerable<LineaCompra> lineas, DateTime fechaCreacion)
        : base(proveedorId, observaciones, lineas, fechaCreacion) { }

    protected override void AplicarConfirmacion(IReadOnlyDictionary<int, Producto> productos, DateTime fecha)
    {
        foreach (var linea in Lineas)
        {
            var producto = ObtenerProducto(productos, linea.ProductoId);
            producto.RegistrarEntrada(linea.Cantidad, linea.CostoUnitario);
            AgregarMovimiento(producto, TipoMovimiento.EntradaCompra, linea.Cantidad, linea.CostoUnitario, fecha);
        }
    }

    protected override void AplicarAnulacion(IReadOnlyDictionary<int, Producto> productos, DateTime fecha)
    {
        // Primero se valida todo para no dejar el inventario a medias si alguna línea falla.
        foreach (var linea in Lineas)
            ObtenerProducto(productos, linea.ProductoId).ValidarReversionEntrada(linea.Cantidad, linea.CostoUnitario);

        foreach (var linea in Lineas)
        {
            var producto = ObtenerProducto(productos, linea.ProductoId);
            producto.RevertirEntrada(linea.Cantidad, linea.CostoUnitario);
            AgregarMovimiento(producto, TipoMovimiento.AnulacionCompra, linea.Cantidad, linea.CostoUnitario, fecha);
        }
    }
}
