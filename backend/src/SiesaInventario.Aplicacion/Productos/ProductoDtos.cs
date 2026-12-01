using System.ComponentModel.DataAnnotations;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Aplicacion.Productos;

public sealed record CrearProductoSolicitud(
    [Required] string Codigo,
    [Required] string Nombre,
    [Required] string UnidadMedida,
    decimal PrecioVenta,
    decimal StockMinimo);

public sealed record ActualizarProductoSolicitud(
    [Required] string Nombre,
    [Required] string UnidadMedida,
    decimal PrecioVenta,
    decimal StockMinimo);

public sealed record ProductoRespuesta(
    int Id,
    string Codigo,
    string Nombre,
    string UnidadMedida,
    decimal PrecioVenta,
    decimal StockMinimo,
    decimal Existencia,
    decimal CostoPromedio,
    decimal ValorInventario,
    bool BajoStockMinimo,
    bool Activo)
{
    public static ProductoRespuesta Desde(Producto p) => new(
        p.Id, p.Codigo, p.Nombre, p.UnidadMedida, p.PrecioVenta, p.StockMinimo,
        p.Existencia, p.CostoPromedio, p.ValorInventario, p.BajoStockMinimo, p.Activo);
}
