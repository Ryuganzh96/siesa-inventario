using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Inventario;
using SiesaInventario.Dominio.Ventas;

namespace SiesaInventario.Dominio.Pruebas.Ventas;

public class VentaPruebas
{
    private static Venta NuevaVenta(params LineaVenta[] lineas) =>
        new(clienteId: 1, null, lineas, Fabrica.Fecha);

    [Fact]
    public void Confirmar_ConExistenciaSuficiente_DescuentaYCapturaElCostoPromedio()
    {
        var producto = Fabrica.Producto(1, existencia: 20m, costo: 1_500m);
        var venta = NuevaVenta(new LineaVenta(1, 5m, 2_000m));

        venta.Confirmar("VE-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);

        Assert.Equal(15m, producto.Existencia);
        Assert.Equal(1_500m, producto.CostoPromedio);
        var linea = Assert.Single(venta.Lineas);
        Assert.Equal(1_500m, linea.CostoUnitario);
        Assert.Equal(2_500m, venta.Utilidad); // 5 × (2.000 − 1.500)

        var movimiento = Assert.Single(venta.Movimientos);
        Assert.Equal(TipoMovimiento.SalidaVenta, movimiento.Tipo);
        Assert.Equal(15m, movimiento.SaldoCantidad);
    }

    [Fact]
    public void Confirmar_SinExistenciaSuficiente_RechazaLaVentaCompleta()
    {
        var conStock = Fabrica.Producto(1, "P-001", existencia: 10m, costo: 100m);
        var sinStock = Fabrica.Producto(2, "P-002", existencia: 3m, costo: 100m);
        var venta = NuevaVenta(new LineaVenta(1, 5m, 200m), new LineaVenta(2, 5m, 200m));

        var error = Assert.Throws<ExcepcionDominio>(() =>
            venta.Confirmar("VE-000001", Fabrica.Diccionario(conStock, sinStock), Fabrica.Fecha));

        Assert.Contains("P-002: disponible 3, solicitado 5", error.Message);
        Assert.Equal(10m, conStock.Existencia); // ninguna línea afectó el inventario
        Assert.Equal(3m, sinStock.Existencia);
        Assert.Equal(EstadoDocumento.Borrador, venta.Estado);
        Assert.Empty(venta.Movimientos);
    }

    [Fact]
    public void Confirmar_PorExactamenteLaExistencia_DejaElProductoEnCero()
    {
        var producto = Fabrica.Producto(1, existencia: 5m, costo: 100m);
        var venta = NuevaVenta(new LineaVenta(1, 5m, 150m));

        venta.Confirmar("VE-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);

        Assert.Equal(0m, producto.Existencia);
    }

    [Fact]
    public void Anular_ReingresaAlCostoConElQueSalio()
    {
        var producto = Fabrica.Producto(1, existencia: 10m, costo: 1_000m);
        var venta = NuevaVenta(new LineaVenta(1, 5m, 2_000m));
        venta.Confirmar("VE-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);
        producto.RegistrarEntrada(5m, 2_000m); // costo pasa a 1.500 con 10 u.

        venta.Anular(Fabrica.Diccionario(producto), Fabrica.Fecha);

        // (10 × 1.500 + 5 × 1.000) / 15 = 1.333,3333
        Assert.Equal(15m, producto.Existencia);
        Assert.Equal(1_333.3333m, producto.CostoPromedio);
        Assert.Equal(EstadoDocumento.Anulado, venta.Estado);
        Assert.Equal(TipoMovimiento.AnulacionVenta, venta.Movimientos.Last().Tipo);
        Assert.Equal(1_000m, venta.Movimientos.Last().CostoUnitario);
    }

    [Fact]
    public void Anular_VentaAnulada_LanzaExcepcion()
    {
        var producto = Fabrica.Producto(1, existencia: 10m, costo: 1_000m);
        var venta = NuevaVenta(new LineaVenta(1, 5m, 2_000m));
        venta.Confirmar("VE-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);
        venta.Anular(Fabrica.Diccionario(producto), Fabrica.Fecha);

        Assert.Throws<ExcepcionDominio>(() => venta.Anular(Fabrica.Diccionario(producto), Fabrica.Fecha));
        Assert.Equal(10m, producto.Existencia);
    }

    [Fact]
    public void Utilidad_EnBorrador_EsNula()
    {
        var venta = NuevaVenta(new LineaVenta(1, 5m, 2_000m));

        Assert.Null(venta.Utilidad);
    }
}
