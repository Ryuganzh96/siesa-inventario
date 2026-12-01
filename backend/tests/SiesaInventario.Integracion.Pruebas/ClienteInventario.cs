using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using SiesaInventario.Aplicacion.Documentos;
using SiesaInventario.Aplicacion.Inventario;
using SiesaInventario.Aplicacion.Productos;
using SiesaInventario.Aplicacion.Terceros;

namespace SiesaInventario.Integracion.Pruebas;

/// <summary>Cliente HTTP tipado para escribir las pruebas en el lenguaje del negocio.</summary>
public sealed class ClienteInventario(HttpClient http)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<ProductoRespuesta> CrearProductoAsync(string? codigo = null) =>
        await LeerAsync<ProductoRespuesta>(await http.PostAsJsonAsync("/api/productos",
            new CrearProductoSolicitud(codigo ?? CodigoUnico(), "Producto de prueba", "UND", 1_000m, 0m)));

    public async Task<ProductoRespuesta> ObtenerProductoAsync(int id) =>
        (await http.GetFromJsonAsync<ProductoRespuesta>($"/api/productos/{id}", Json))!;

    public async Task<KardexRespuesta> KardexAsync(int productoId) =>
        (await http.GetFromJsonAsync<KardexRespuesta>($"/api/productos/{productoId}/kardex", Json))!;

    public async Task<TerceroRespuesta> CrearTerceroAsync(bool esCliente, bool esProveedor) =>
        await LeerAsync<TerceroRespuesta>(await http.PostAsJsonAsync("/api/terceros",
            new GuardarTerceroSolicitud(CodigoUnico(), "Tercero de prueba", null, null, esCliente, esProveedor)));

    public async Task<DocumentoRespuesta> CrearDocumentoAsync(string recurso, int terceroId, int productoId, decimal cantidad, decimal valor) =>
        await LeerAsync<DocumentoRespuesta>(await http.PostAsJsonAsync($"/api/{recurso}",
            new GuardarDocumentoSolicitud(terceroId, null, [new LineaDocumentoSolicitud(productoId, cantidad, valor)])));

    public Task<HttpResponseMessage> ConfirmarAsync(string recurso, int id) => http.PostAsync($"/api/{recurso}/{id}/confirmar", null);

    public Task<HttpResponseMessage> AnularAsync(string recurso, int id) => http.PostAsync($"/api/{recurso}/{id}/anular", null);

    public Task<HttpResponseMessage> EditarAsync(string recurso, int id, int terceroId, int productoId) =>
        http.PutAsJsonAsync($"/api/{recurso}/{id}",
            new GuardarDocumentoSolicitud(terceroId, null, [new LineaDocumentoSolicitud(productoId, 1m, 1m)]));

    public Task<HttpResponseMessage> CrearProductoCrudoAsync(string codigo) =>
        http.PostAsJsonAsync("/api/productos", new CrearProductoSolicitud(codigo, "Duplicado", "UND", 1m, 0m));

    /// <summary>Crea y confirma un documento; falla la prueba si no se pudo confirmar.</summary>
    public async Task<DocumentoRespuesta> RegistrarAsync(string recurso, int terceroId, int productoId, decimal cantidad, decimal valor)
    {
        var documento = await CrearDocumentoAsync(recurso, terceroId, productoId, cantidad, valor);
        return await LeerAsync<DocumentoRespuesta>(await ConfirmarAsync(recurso, documento.Id));
    }

    public static async Task<T> LeerAsync<T>(HttpResponseMessage respuesta)
    {
        if (!respuesta.IsSuccessStatusCode)
            throw new HttpRequestException($"{(int)respuesta.StatusCode}: {await respuesta.Content.ReadAsStringAsync()}",
                null, respuesta.StatusCode);
        return (await respuesta.Content.ReadFromJsonAsync<T>(Json))!;
    }

    public static async Task<string> DetalleErrorAsync(HttpResponseMessage respuesta) =>
        (await respuesta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("detail").GetString() ?? string.Empty;

    private static string CodigoUnico() => $"T-{Guid.NewGuid():N}"[..20];
}

public static class Recursos
{
    public const string Compras = "compras";
    public const string Ventas = "ventas";
}

public static class EstadoHttp
{
    public static void Es(HttpStatusCode esperado, HttpResponseMessage respuesta) =>
        Assert.Equal(esperado, respuesta.StatusCode);
}
