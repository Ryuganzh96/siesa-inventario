using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Inventario;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Dominio.Ventas;

/// <summary>
/// Venta a un cliente. Al confirmarse valida existencias de todas las líneas y retira la
/// mercancía al costo promedio vigente; al anularse la reingresa a ese mismo costo.
/// </summary>
public sealed class Venta : DocumentoInventario<LineaVenta>
{
    protected override string NombreDocumento => "venta";

    public decimal? Utilidad => Estado == EstadoDocumento.Borrador ? null : Lineas.Sum(l => l.Utilidad ?? 0);

    private Venta() { }

    public Venta(int clienteId, string? observaciones, IEnumerable<LineaVenta> lineas, DateTime fechaCreacion)
        : base(clienteId, observaciones, lineas, fechaCreacion) { }

    protected override void AplicarConfirmacion(IReadOnlyDictionary<int, Producto> productos, DateTime fecha)
    {
        ValidarExistencias(productos);

        foreach (var linea in Lineas)
        {
            var producto = ObtenerProducto(productos, linea.ProductoId);
            linea.FijarCosto(producto.CostoPromedio);
            producto.RegistrarSalida(linea.Cantidad);
            AgregarMovimiento(producto, TipoMovimiento.SalidaVenta, linea.Cantidad, producto.CostoPromedio, fecha);
        }
    }

    protected override void AplicarAnulacion(IReadOnlyDictionary<int, Producto> productos, DateTime fecha)
    {
        foreach (var linea in Lineas)
        {
            var producto = ObtenerProducto(productos, linea.ProductoId);
            var costo = linea.CostoUnitario ?? producto.CostoPromedio;
            producto.RevertirSalida(linea.Cantidad, costo);
            AgregarMovimiento(producto, TipoMovimiento.AnulacionVenta, linea.Cantidad, costo, fecha);
        }
    }

    /// <summary>Reúne todos los faltantes en un solo mensaje y rechaza la venta completa.</summary>
    private void ValidarExistencias(IReadOnlyDictionary<int, Producto> productos)
    {
        var faltantes = Lineas
            .Select(linea => (linea, producto: ObtenerProducto(productos, linea.ProductoId)))
            .Where(x => x.producto.Existencia < x.linea.Cantidad)
            .Select(x => $"{x.producto.Codigo}: disponible {x.producto.Existencia:0.##}, solicitado {x.linea.Cantidad:0.##}")
            .ToList();

        if (faltantes.Count > 0)
            throw new ExcepcionDominio($"Existencia insuficiente. {string.Join("; ", faltantes)}.");
    }
}
