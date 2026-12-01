using System.Net;

namespace SiesaInventario.Integracion.Pruebas;

[Collection(ColeccionApi.Nombre)]
public sealed class ConcurrenciaPruebas(FabricaApi fabrica)
{
    [Fact]
    public async Task VentasSimultaneas_NuncaDejanLaExistenciaNegativa()
    {
        var api = new ClienteInventario(fabrica.CreateClient());
        var producto = await api.CrearProductoAsync();
        var proveedor = await api.CrearTerceroAsync(false, true);
        var cliente = await api.CrearTerceroAsync(true, false);
        await api.RegistrarAsync(Recursos.Compras, proveedor.Id, producto.Id, 10m, 1_000m);

        // 5 ventas de 3 unidades sobre 10 disponibles: solo 3 pueden confirmarse.
        var borradores = new List<int>();
        for (var i = 0; i < 5; i++)
            borradores.Add((await api.CrearDocumentoAsync(Recursos.Ventas, cliente.Id, producto.Id, 3m, 2_000m)).Id);

        // Cada confirmación usa su propio cliente HTTP (y por lo tanto su propio DbContext).
        var respuestas = await Task.WhenAll(borradores.Select(id =>
            new ClienteInventario(fabrica.CreateClient()).ConfirmarAsync(Recursos.Ventas, id)));

        Assert.Equal(3, respuestas.Count(r => r.StatusCode == HttpStatusCode.OK));
        Assert.Equal(2, respuestas.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity));

        var final = await api.ObtenerProductoAsync(producto.Id);
        Assert.Equal(1m, final.Existencia);

        var kardex = await api.KardexAsync(producto.Id);
        Assert.Equal(final.Existencia, kardex.Movimientos[^1].SaldoCantidad);
        Assert.All(kardex.Movimientos, m => Assert.True(m.SaldoCantidad >= 0));
    }
}
