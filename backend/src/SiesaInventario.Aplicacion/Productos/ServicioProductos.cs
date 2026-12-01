using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Excepciones;
using SiesaInventario.Aplicacion.Inventario;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Aplicacion.Productos;

/// <summary>Casos de uso del catálogo de productos.</summary>
public sealed class ServicioProductos(
    IRepositorioProductos productos,
    IConsultasInventario consultas,
    IUnidadDeTrabajo unidadDeTrabajo)
{
    private const string Recurso = "un producto";

    public async Task<IReadOnlyList<ProductoRespuesta>> ListarAsync(string? buscar, bool soloActivos, CancellationToken ct) =>
        (await productos.ListarAsync(buscar, soloActivos, ct)).Select(ProductoRespuesta.Desde).ToList();

    public async Task<ProductoRespuesta> ObtenerAsync(int id, CancellationToken ct) =>
        ProductoRespuesta.Desde(await ObtenerExistenteAsync(id, ct));

    public async Task<ProductoRespuesta> CrearAsync(CrearProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = new Producto(solicitud.Codigo, solicitud.Nombre, solicitud.UnidadMedida,
            solicitud.PrecioVenta, solicitud.StockMinimo);

        if (await productos.ExisteCodigoAsync(producto.Codigo, ct))
            throw new ConflictoException($"Ya existe un producto con el código {producto.Codigo}.");

        productos.Agregar(producto);
        await unidadDeTrabajo.GuardarCambiosAsync(ct);
        return ProductoRespuesta.Desde(producto);
    }

    public async Task<ProductoRespuesta> ActualizarAsync(int id, ActualizarProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = await ObtenerExistenteAsync(id, ct);
        producto.Actualizar(solicitud.Nombre, solicitud.UnidadMedida, solicitud.PrecioVenta, solicitud.StockMinimo);
        await unidadDeTrabajo.GuardarCambiosAsync(ct);
        return ProductoRespuesta.Desde(producto);
    }

    public async Task<ProductoRespuesta> CambiarEstadoAsync(int id, bool activo, CancellationToken ct)
    {
        var producto = await ObtenerExistenteAsync(id, ct);
        if (activo) producto.Activar(); else producto.Inactivar();
        await unidadDeTrabajo.GuardarCambiosAsync(ct);
        return ProductoRespuesta.Desde(producto);
    }

    public async Task<KardexRespuesta> KardexAsync(int id, CancellationToken ct)
    {
        var producto = await ObtenerExistenteAsync(id, ct);
        var movimientos = await consultas.KardexAsync(id, ct);
        return new KardexRespuesta(ProductoRespuesta.Desde(producto), movimientos);
    }

    private async Task<Producto> ObtenerExistenteAsync(int id, CancellationToken ct) =>
        await productos.ObtenerAsync(id, ct) ?? throw new RecursoNoEncontradoException(Recurso, id);
}
