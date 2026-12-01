using System.Net;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Integracion.Pruebas;

/// <summary>Reglas de negocio verificadas de punta a punta: HTTP → servicios → PostgreSQL.</summary>
[Collection(ColeccionApi.Nombre)]
public sealed class FlujoInventarioPruebas(FabricaApi fabrica)
{
    private readonly ClienteInventario _api = new(fabrica.CreateClient());

    [Fact]
    public async Task ComprasYVenta_CalculanCostoPromedioYElKardexCuadraConLaExistencia()
    {
        var producto = await _api.CrearProductoAsync();
        var proveedor = await _api.CrearTerceroAsync(esCliente: false, esProveedor: true);
        var cliente = await _api.CrearTerceroAsync(esCliente: true, esProveedor: false);

        await _api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 10m, 1_000m);
        await _api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 10m, 2_000m);
        var venta = await _api.RegistrarAsync(Recursos.Ventas, cliente.Id, producto.Id, 5m, 3_000m);

        var actualizado = await _api.ObtenerProductoAsync(producto.Id);
        Assert.Equal(15m, actualizado.Existencia);
        Assert.Equal(1_500m, actualizado.CostoPromedio);
        Assert.Equal(7_500m, venta.Utilidad);

        var kardex = await _api.KardexAsync(producto.Id);
        Assert.Equal(3, kardex.Movimientos.Count);
        Assert.Equal(actualizado.Existencia, kardex.Movimientos[^1].SaldoCantidad);
    }

    [Fact]
    public async Task Venta_SinExistenciaSuficiente_Retorna422YNoAfectaElInventario()
    {
        var producto = await _api.CrearProductoAsync();
        var proveedor = await _api.CrearTerceroAsync(false, true);
        var cliente = await _api.CrearTerceroAsync(true, false);
        await _api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 3m, 1_000m);

        var venta = await _api.CrearDocumentoAsync(Recursos.Ventas, cliente.Id, producto.Id, 5m, 2_000m);
        var respuesta = await _api.ConfirmarAsync(Recursos.Ventas, venta.Id);

        EstadoHttp.Es(HttpStatusCode.UnprocessableEntity, respuesta);
        Assert.Contains("disponible 3, solicitado 5", await ClienteInventario.DetalleErrorAsync(respuesta));
        Assert.Equal(3m, (await _api.ObtenerProductoAsync(producto.Id)).Existencia);
        Assert.Single((await _api.KardexAsync(producto.Id)).Movimientos);
    }

    [Fact]
    public async Task AnularCompra_CuyaMercanciaYaSeVendio_Retorna422()
    {
        var producto = await _api.CrearProductoAsync();
        var proveedor = await _api.CrearTerceroAsync(false, true);
        var cliente = await _api.CrearTerceroAsync(true, false);
        var compra = await _api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 10m, 1_000m);
        await _api.RegistrarAsync(Recursos.Ventas, cliente.Id, producto.Id, 8m, 2_000m);

        var respuesta = await _api.AnularAsync(Recursos.Compras, compra.Id);

        EstadoHttp.Es(HttpStatusCode.UnprocessableEntity, respuesta);
        Assert.Equal(2m, (await _api.ObtenerProductoAsync(producto.Id)).Existencia);
    }

    [Fact]
    public async Task AnularVenta_ReingresaLaMercanciaYDejaElDocumentoAnulado()
    {
        var producto = await _api.CrearProductoAsync();
        var proveedor = await _api.CrearTerceroAsync(false, true);
        var cliente = await _api.CrearTerceroAsync(true, false);
        await _api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 10m, 1_000m);
        var venta = await _api.RegistrarAsync(Recursos.Ventas, cliente.Id, producto.Id, 4m, 2_000m);

        var anulada = await ClienteInventario.LeerAsync<Aplicacion.Documentos.DocumentoRespuesta>(
            await _api.AnularAsync(Recursos.Ventas, venta.Id));

        Assert.Equal(EstadoDocumento.Anulado, anulada.Estado);
        Assert.Equal(10m, (await _api.ObtenerProductoAsync(producto.Id)).Existencia);
    }

    [Fact]
    public async Task DocumentoConfirmado_NoSePuedeEditarNiEliminar()
    {
        var producto = await _api.CrearProductoAsync();
        var proveedor = await _api.CrearTerceroAsync(false, true);
        var compra = await _api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 1m, 100m);

        EstadoHttp.Es(HttpStatusCode.UnprocessableEntity, await _api.EditarAsync(Recursos.Compras, compra.Id, proveedor.Id, producto.Id));
        EstadoHttp.Es(HttpStatusCode.UnprocessableEntity, await fabrica.CreateClient().DeleteAsync($"/api/compras/{compra.Id}"));
    }

    [Fact]
    public async Task Consecutivos_SeAsignanAlConfirmarYSonSecuenciales()
    {
        var producto = await _api.CrearProductoAsync();
        var proveedor = await _api.CrearTerceroAsync(false, true);

        var borrador = await _api.CrearDocumentoAsync(Recursos.Compras, proveedor.Id, producto.Id, 1m, 100m);
        var primera = await ClienteInventario.LeerAsync<Aplicacion.Documentos.DocumentoRespuesta>(
            await _api.ConfirmarAsync(Recursos.Compras, borrador.Id));
        var segunda = await _api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 1m, 100m);

        Assert.Null(borrador.Numero);
        Assert.Matches(@"^CO-\d{6}$", primera.Numero!);
        Assert.Equal(int.Parse(primera.Numero![3..]) + 1, int.Parse(segunda.Numero![3..]));
    }

    [Fact]
    public async Task Producto_ConCodigoRepetido_Retorna409()
    {
        var producto = await _api.CrearProductoAsync();

        EstadoHttp.Es(HttpStatusCode.Conflict, await _api.CrearProductoCrudoAsync(producto.Codigo.ToLowerInvariant()));
    }
}
