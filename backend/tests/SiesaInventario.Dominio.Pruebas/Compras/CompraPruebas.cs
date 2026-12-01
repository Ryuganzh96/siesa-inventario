using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Compras;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Inventario;

namespace SiesaInventario.Dominio.Pruebas.Compras;

public class CompraPruebas
{
    private static Compra NuevaCompra(params LineaCompra[] lineas) =>
        new(proveedorId: 1, "Compra de prueba", lineas, Fabrica.Fecha);

    [Fact]
    public void Crear_QuedaEnBorradorSinNumeroYConTotalCalculado()
    {
        var compra = NuevaCompra(new LineaCompra(1, 10m, 1_000m), new LineaCompra(2, 2m, 2_500m));

        Assert.Equal(EstadoDocumento.Borrador, compra.Estado);
        Assert.Null(compra.Numero);
        Assert.Equal(15_000m, compra.Total);
    }

    [Fact]
    public void Crear_SinLineas_LanzaExcepcion()
    {
        Assert.Throws<ExcepcionDominio>(() => NuevaCompra());
    }

    [Fact]
    public void Crear_ConProductoRepetido_LanzaExcepcion()
    {
        var error = Assert.Throws<ExcepcionDominio>(() =>
            NuevaCompra(new LineaCompra(1, 1m, 100m), new LineaCompra(1, 2m, 100m)));

        Assert.Contains("repetido", error.Message);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(-1, 100)]
    [InlineData(1, -100)]
    public void Linea_ConCantidadOCostoInvalido_LanzaExcepcion(decimal cantidad, decimal costo)
    {
        Assert.Throws<ExcepcionDominio>(() => new LineaCompra(1, cantidad, costo));
    }

    [Fact]
    public void Confirmar_IngresaInventarioAsignaNumeroYRegistraKardex()
    {
        var producto = Fabrica.Producto(1);
        var compra = NuevaCompra(new LineaCompra(1, 10m, 1_000m));

        compra.Confirmar("CO-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);

        Assert.Equal(EstadoDocumento.Confirmado, compra.Estado);
        Assert.Equal("CO-000001", compra.Numero);
        Assert.Equal(10m, producto.Existencia);
        Assert.Equal(1_000m, producto.CostoPromedio);

        var movimiento = Assert.Single(compra.Movimientos);
        Assert.Equal(TipoMovimiento.EntradaCompra, movimiento.Tipo);
        Assert.Equal(10m, movimiento.SaldoCantidad);
        Assert.Equal(1_000m, movimiento.CostoPromedioResultante);
    }

    [Fact]
    public void Confirmar_ConProductoInactivo_LanzaExcepcionYNoMueveInventario()
    {
        var producto = Fabrica.Producto(1);
        producto.Inactivar();
        var compra = NuevaCompra(new LineaCompra(1, 10m, 1_000m));

        Assert.Throws<ExcepcionDominio>(() => compra.Confirmar("CO-000001", Fabrica.Diccionario(producto), Fabrica.Fecha));
        Assert.Equal(0m, producto.Existencia);
        Assert.Equal(EstadoDocumento.Borrador, compra.Estado);
    }

    [Fact]
    public void Confirmar_DosVeces_LanzaExcepcion()
    {
        var producto = Fabrica.Producto(1);
        var compra = NuevaCompra(new LineaCompra(1, 10m, 1_000m));
        compra.Confirmar("CO-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);

        Assert.Throws<ExcepcionDominio>(() => compra.Confirmar("CO-000002", Fabrica.Diccionario(producto), Fabrica.Fecha));
        Assert.Equal(10m, producto.Existencia);
    }

    [Fact]
    public void Actualizar_CompraConfirmada_LanzaExcepcionIndicandoQueSoloSePuedeAnular()
    {
        var producto = Fabrica.Producto(1);
        var compra = NuevaCompra(new LineaCompra(1, 10m, 1_000m));
        compra.Confirmar("CO-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);

        Assert.Throws<ExcepcionDominio>(() => compra.Actualizar(1, null, [new LineaCompra(1, 99m, 1m)]));
        Assert.Throws<ExcepcionDominio>(compra.AsegurarEliminable);
    }

    [Fact]
    public void Actualizar_EnBorrador_ReemplazaLineasYTotal()
    {
        var compra = NuevaCompra(new LineaCompra(1, 10m, 1_000m));

        compra.Actualizar(2, "Nueva", [new LineaCompra(3, 1m, 500m)]);

        Assert.Equal(2, compra.TerceroId);
        Assert.Equal(500m, compra.Total);
        Assert.Single(compra.Lineas);
    }

    [Fact]
    public void Anular_RetiraInventarioRecalculaCostoYGeneraMovimientoDeReversion()
    {
        var producto = Fabrica.Producto(1, existencia: 10m, costo: 1_000m);
        var compra = NuevaCompra(new LineaCompra(1, 10m, 2_000m));
        compra.Confirmar("CO-000001", Fabrica.Diccionario(producto), Fabrica.Fecha);
        Assert.Equal(1_500m, producto.CostoPromedio);

        compra.Anular(Fabrica.Diccionario(producto), Fabrica.Fecha);

        Assert.Equal(EstadoDocumento.Anulado, compra.Estado);
        Assert.Equal(10m, producto.Existencia);
        Assert.Equal(1_000m, producto.CostoPromedio);
        Assert.Equal(TipoMovimiento.AnulacionCompra, compra.Movimientos.Last().Tipo);
    }

    [Fact]
    public void Anular_CuandoLaMercanciaYaSeVendio_LanzaExcepcionSinModificarNingunaLinea()
    {
        var conStock = Fabrica.Producto(1, "P-001");
        var vendido = Fabrica.Producto(2, "P-002");
        var productos = Fabrica.Diccionario(conStock, vendido);
        var compra = NuevaCompra(new LineaCompra(1, 5m, 100m), new LineaCompra(2, 10m, 100m));
        compra.Confirmar("CO-000001", productos, Fabrica.Fecha);
        vendido.RegistrarSalida(8m);

        Assert.Throws<ExcepcionDominio>(() => compra.Anular(productos, Fabrica.Fecha));

        Assert.Equal(5m, conStock.Existencia); // la primera línea tampoco se revirtió
        Assert.Equal(2m, vendido.Existencia);
        Assert.Equal(EstadoDocumento.Confirmado, compra.Estado);
    }

    [Fact]
    public void Anular_CompraEnBorrador_LanzaExcepcion()
    {
        var compra = NuevaCompra(new LineaCompra(1, 10m, 1_000m));

        Assert.Throws<ExcepcionDominio>(() => compra.Anular(Fabrica.Diccionario(Fabrica.Producto(1)), Fabrica.Fecha));
    }
}
