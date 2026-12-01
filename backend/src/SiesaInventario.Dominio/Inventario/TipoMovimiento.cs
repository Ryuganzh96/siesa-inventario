namespace SiesaInventario.Dominio.Inventario;

public enum TipoMovimiento
{
    EntradaCompra = 1,
    AnulacionCompra = 2,
    SalidaVenta = 3,
    AnulacionVenta = 4
}

public static class TipoMovimientoExtensiones
{
    public static bool EsEntrada(this TipoMovimiento tipo) =>
        tipo is TipoMovimiento.EntradaCompra or TipoMovimiento.AnulacionVenta;
}
