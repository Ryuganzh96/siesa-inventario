using SiesaInventario.Aplicacion.Productos;
using SiesaInventario.Dominio.Inventario;

namespace SiesaInventario.Aplicacion.Inventario;

public sealed record MovimientoKardexRespuesta(
    long Id,
    DateTime Fecha,
    TipoMovimiento Tipo,
    string Documento,
    int? CompraId,
    int? VentaId,
    decimal Entrada,
    decimal Salida,
    decimal CostoUnitario,
    decimal SaldoCantidad,
    decimal CostoPromedio);

public sealed record KardexRespuesta(ProductoRespuesta Producto, IReadOnlyList<MovimientoKardexRespuesta> Movimientos);

public sealed record ResumenInventarioRespuesta(
    int ProductosActivos,
    decimal ValorInventario,
    int ComprasConfirmadas,
    int VentasConfirmadas,
    decimal TotalVentas,
    IReadOnlyList<ProductoRespuesta> ProductosBajoStock);
