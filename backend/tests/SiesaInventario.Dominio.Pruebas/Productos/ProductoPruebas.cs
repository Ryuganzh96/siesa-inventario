using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Dominio.Pruebas.Productos;

public class ProductoPruebas
{
    private static Producto NuevoProducto() => new("p-001", "Tornillo", "und", 500m, 5m);

    [Fact]
    public void Crear_NormalizaCodigoEIniciaSinExistenciaNiCosto()
    {
        var producto = NuevoProducto();

        Assert.Equal("P-001", producto.Codigo);
        Assert.Equal("UND", producto.UnidadMedida);
        Assert.Equal(0m, producto.Existencia);
        Assert.Equal(0m, producto.CostoPromedio);
        Assert.True(producto.Activo);
    }

    [Theory]
    [InlineData("", "Tornillo", 1, 0)]
    [InlineData("P-1", " ", 1, 0)]
    [InlineData("P-1", "Tornillo", -1, 0)]
    [InlineData("P-1", "Tornillo", 1, -1)]
    public void Crear_ConDatosInvalidos_LanzaExcepcionDominio(string codigo, string nombre, decimal precio, decimal stockMinimo)
    {
        Assert.Throws<ExcepcionDominio>(() => new Producto(codigo, nombre, "UND", precio, stockMinimo));
    }

    [Fact]
    public void RegistrarEntrada_PrimeraCompra_TomaElCostoDeLaCompra()
    {
        var producto = NuevoProducto();

        producto.RegistrarEntrada(10m, 1_000m);

        Assert.Equal(10m, producto.Existencia);
        Assert.Equal(1_000m, producto.CostoPromedio);
    }

    [Fact]
    public void RegistrarEntrada_SegundaCompra_CalculaCostoPromedioPonderado()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(10m, 1_000m);

        producto.RegistrarEntrada(30m, 2_000m);

        // (10 × 1.000 + 30 × 2.000) / 40 = 1.750
        Assert.Equal(40m, producto.Existencia);
        Assert.Equal(1_750m, producto.CostoPromedio);
    }

    [Fact]
    public void RegistrarEntrada_ConCostoPeriodico_RedondeaACuatroDecimales()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(1m, 1m);
        producto.RegistrarEntrada(2m, 2m);

        // 5 / 3 = 1,66666… → 1,6667
        Assert.Equal(1.6667m, producto.CostoPromedio);
    }

    [Fact]
    public void RegistrarSalida_ConExistenciaSuficiente_DescuentaSinCambiarCosto()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(20m, 1_500m);

        producto.RegistrarSalida(5m);

        Assert.Equal(15m, producto.Existencia);
        Assert.Equal(1_500m, producto.CostoPromedio);
    }

    [Fact]
    public void RegistrarSalida_SinExistenciaSuficiente_LanzaExcepcionYNoModifica()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(3m, 1_000m);

        var error = Assert.Throws<ExcepcionDominio>(() => producto.RegistrarSalida(5m));

        Assert.Contains("Existencia insuficiente para P-001", error.Message);
        Assert.Equal(3m, producto.Existencia);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void RegistrarEntrada_ConCantidadNoPositiva_LanzaExcepcion(decimal cantidad)
    {
        var producto = NuevoProducto();

        Assert.Throws<ExcepcionDominio>(() => producto.RegistrarEntrada(cantidad, 100m));
    }

    [Fact]
    public void RevertirEntrada_DevuelveElCostoPromedioAnterior()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(10m, 1_000m);
        producto.RegistrarEntrada(10m, 2_000m);

        producto.RevertirEntrada(10m, 2_000m);

        Assert.Equal(10m, producto.Existencia);
        Assert.Equal(1_000m, producto.CostoPromedio);
    }

    [Fact]
    public void RevertirEntrada_QueDejaExistenciaEnCero_ReiniciaElCosto()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(10m, 1_000m);

        producto.RevertirEntrada(10m, 1_000m);

        Assert.Equal(0m, producto.Existencia);
        Assert.Equal(0m, producto.CostoPromedio);
    }

    [Fact]
    public void RevertirEntrada_CuandoLaMercanciaYaSeVendio_LanzaExcepcion()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(10m, 1_000m);
        producto.RegistrarSalida(8m);

        Assert.Throws<ExcepcionDominio>(() => producto.RevertirEntrada(10m, 1_000m));
        Assert.Equal(2m, producto.Existencia);
    }

    [Fact]
    public void RevertirEntrada_QueDejariaValorNegativo_LanzaExcepcion()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(10m, 1_000m);
        producto.RegistrarEntrada(10m, 3_000m); // 20 u. a 2.000 = 40.000
        producto.RegistrarSalida(9m);            // 11 u. a 2.000 = 22.000

        // Retirar 10 u. a 3.000 = 30.000 dejaría 1 u. con valor −8.000
        Assert.Throws<ExcepcionDominio>(() => producto.RevertirEntrada(10m, 3_000m));
    }

    [Fact]
    public void RevertirSalida_ReingresaAlCostoOriginalYRecalculaPromedio()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(10m, 1_000m);
        producto.RegistrarSalida(5m);
        producto.RegistrarEntrada(5m, 2_000m); // 10 u. a 1.500

        producto.RevertirSalida(5m, 1_000m);   // (15.000 + 5.000) / 15

        Assert.Equal(15m, producto.Existencia);
        Assert.Equal(1_333.3333m, producto.CostoPromedio);
    }

    [Fact]
    public void BajoStockMinimo_SeMarcaCuandoLaExistenciaEsMenorAlMinimo()
    {
        var producto = NuevoProducto(); // mínimo 5
        producto.RegistrarEntrada(4m, 100m);

        Assert.True(producto.BajoStockMinimo);

        producto.RegistrarEntrada(1m, 100m);
        Assert.False(producto.BajoStockMinimo);
    }

    [Fact]
    public void AsegurarActivo_ProductoInactivo_LanzaExcepcion()
    {
        var producto = NuevoProducto();
        producto.Inactivar();

        Assert.Throws<ExcepcionDominio>(producto.AsegurarActivo);
    }
}
