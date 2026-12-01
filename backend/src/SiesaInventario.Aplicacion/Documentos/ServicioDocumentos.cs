using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Excepciones;
using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Aplicacion.Documentos;

/// <summary>
/// Flujo común de compras y ventas: crear y editar borradores, eliminar, confirmar y anular.
/// Las subclases definen solo lo que cambia (tipo de documento, rol del tercero, construcción
/// de líneas). Confirmar y anular corren en una transacción con bloqueo de filas.
/// </summary>
public abstract class ServicioDocumentos<TDocumento, TLinea>(
    IRepositorioDocumentos<TDocumento> documentos,
    IRepositorioProductos productos,
    IRepositorioTerceros terceros,
    IGeneradorConsecutivos consecutivos,
    IUnidadDeTrabajo unidadDeTrabajo,
    IReloj reloj)
    where TDocumento : DocumentoInventario<TLinea>
    where TLinea : LineaDocumento
{
    protected abstract TipoDocumento Tipo { get; }

    /// <summary>Texto para mensajes de "no encontrado" ("una compra", "una venta").</summary>
    protected abstract string Recurso { get; }

    protected abstract void ValidarRolTercero(Tercero tercero);

    protected abstract TLinea CrearLinea(LineaDocumentoSolicitud linea);

    protected abstract TDocumento CrearDocumento(int terceroId, string? observaciones, IEnumerable<TLinea> lineas, DateTime fecha);

    protected virtual decimal? CostoDeLinea(TLinea linea) => null;

    protected virtual decimal? UtilidadDe(TDocumento documento) => null;

    public async Task<IReadOnlyList<DocumentoResumenRespuesta>> ListarAsync(EstadoDocumento? estado, CancellationToken ct) =>
        (await documentos.ListarAsync(estado, ct))
            .Select(d => new DocumentoResumenRespuesta(d.Id, d.Numero, d.Tercero?.Nombre ?? string.Empty,
                d.Estado, d.FechaCreacion, d.FechaConfirmacion, d.Total))
            .ToList();

    public async Task<DocumentoRespuesta> ObtenerAsync(int id, CancellationToken ct) =>
        Mapear(await documentos.ObtenerAsync(id, ct) ?? throw new RecursoNoEncontradoException(Recurso, id));

    public async Task<DocumentoRespuesta> CrearAsync(GuardarDocumentoSolicitud solicitud, CancellationToken ct)
    {
        await ValidarReferenciasAsync(solicitud, ct);
        var documento = CrearDocumento(solicitud.TerceroId, solicitud.Observaciones,
            solicitud.Lineas.Select(CrearLinea), reloj.Ahora);

        documentos.Agregar(documento);
        await unidadDeTrabajo.GuardarCambiosAsync(ct);
        return await ObtenerAsync(documento.Id, ct);
    }

    public async Task<DocumentoRespuesta> ActualizarAsync(int id, GuardarDocumentoSolicitud solicitud, CancellationToken ct)
    {
        var documento = await ObtenerExistenteAsync(id, ct);
        await ValidarReferenciasAsync(solicitud, ct);
        documento.Actualizar(solicitud.TerceroId, solicitud.Observaciones, solicitud.Lineas.Select(CrearLinea));

        await unidadDeTrabajo.GuardarCambiosAsync(ct);
        return await ObtenerAsync(id, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct)
    {
        var documento = await ObtenerExistenteAsync(id, ct);
        documento.AsegurarEliminable();
        documentos.Eliminar(documento);
        await unidadDeTrabajo.GuardarCambiosAsync(ct);
    }

    public async Task<DocumentoRespuesta> ConfirmarAsync(int id, CancellationToken ct)
    {
        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            var documento = await ObtenerParaActualizarAsync(id, ct);
            var productosBloqueados = await productos.ObtenerParaActualizarAsync(IdsProductos(documento), ct);
            var numero = await consecutivos.SiguienteAsync(Tipo, ct);

            documento.Confirmar(numero, productosBloqueados, reloj.Ahora);
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }, ct);

        return await ObtenerAsync(id, ct);
    }

    public async Task<DocumentoRespuesta> AnularAsync(int id, CancellationToken ct)
    {
        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            var documento = await ObtenerParaActualizarAsync(id, ct);
            var productosBloqueados = await productos.ObtenerParaActualizarAsync(IdsProductos(documento), ct);

            documento.Anular(productosBloqueados, reloj.Ahora);
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }, ct);

        return await ObtenerAsync(id, ct);
    }

    private async Task<TDocumento> ObtenerExistenteAsync(int id, CancellationToken ct) =>
        await documentos.ObtenerAsync(id, ct) ?? throw new RecursoNoEncontradoException(Recurso, id);

    private async Task<TDocumento> ObtenerParaActualizarAsync(int id, CancellationToken ct) =>
        await documentos.ObtenerParaActualizarAsync(id, ct) ?? throw new RecursoNoEncontradoException(Recurso, id);

    private static IEnumerable<int> IdsProductos(TDocumento documento) =>
        documento.Lineas.Select(l => l.ProductoId).Distinct();

    /// <summary>Verifica que el tercero y los productos referenciados existan y sean válidos.</summary>
    private async Task ValidarReferenciasAsync(GuardarDocumentoSolicitud solicitud, CancellationToken ct)
    {
        var tercero = await terceros.ObtenerAsync(solicitud.TerceroId, ct)
            ?? throw new ExcepcionDominio($"El tercero con id {solicitud.TerceroId} no existe.");
        ValidarRolTercero(tercero);

        var ids = solicitud.Lineas.Select(l => l.ProductoId).Distinct().ToList();
        var encontrados = await productos.ObtenerVariosAsync(ids, ct);
        foreach (var id in ids)
        {
            if (!encontrados.TryGetValue(id, out var producto))
                throw new ExcepcionDominio($"El producto con id {id} no existe.");
            producto.AsegurarActivo();
        }
    }

    private DocumentoRespuesta Mapear(TDocumento d) => new(
        d.Id, d.Numero, d.TerceroId, d.Tercero?.Nombre ?? string.Empty, d.Estado,
        d.FechaCreacion, d.FechaConfirmacion, d.FechaAnulacion, d.Observaciones, d.Total, UtilidadDe(d),
        d.Lineas.OrderBy(l => l.Id).Select(l => new LineaDocumentoRespuesta(
            l.Id, l.ProductoId, l.Producto?.Codigo ?? string.Empty, l.Producto?.Nombre ?? string.Empty,
            l.Cantidad, l.ValorUnitario, CostoDeLinea(l), l.Subtotal)).ToList());
}
