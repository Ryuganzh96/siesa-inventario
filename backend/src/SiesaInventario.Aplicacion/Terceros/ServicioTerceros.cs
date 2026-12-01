using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Excepciones;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Aplicacion.Terceros;

/// <summary>Casos de uso de clientes y proveedores.</summary>
public sealed class ServicioTerceros(IRepositorioTerceros terceros, IUnidadDeTrabajo unidadDeTrabajo)
{
    private const string Recurso = "un tercero";

    public async Task<IReadOnlyList<TerceroRespuesta>> ListarAsync(RolTercero? rol, string? buscar, CancellationToken ct) =>
        (await terceros.ListarAsync(rol, buscar, ct)).Select(TerceroRespuesta.Desde).ToList();

    public async Task<TerceroRespuesta> ObtenerAsync(int id, CancellationToken ct) =>
        TerceroRespuesta.Desde(await ObtenerExistenteAsync(id, ct));

    public async Task<TerceroRespuesta> CrearAsync(GuardarTerceroSolicitud s, CancellationToken ct)
    {
        var tercero = new Tercero(s.Identificacion, s.Nombre, s.Correo, s.Telefono, s.EsCliente, s.EsProveedor);

        if (await terceros.ExisteIdentificacionAsync(tercero.Identificacion, ct))
            throw new ConflictoException($"Ya existe un tercero con la identificación {tercero.Identificacion}.");

        terceros.Agregar(tercero);
        await unidadDeTrabajo.GuardarCambiosAsync(ct);
        return TerceroRespuesta.Desde(tercero);
    }

    /// <summary>Actualiza los datos del tercero. La identificación no cambia porque identifica al tercero.</summary>
    public async Task<TerceroRespuesta> ActualizarAsync(int id, GuardarTerceroSolicitud s, CancellationToken ct)
    {
        var tercero = await ObtenerExistenteAsync(id, ct);
        tercero.Actualizar(s.Nombre, s.Correo, s.Telefono, s.EsCliente, s.EsProveedor);
        await unidadDeTrabajo.GuardarCambiosAsync(ct);
        return TerceroRespuesta.Desde(tercero);
    }

    private async Task<Tercero> ObtenerExistenteAsync(int id, CancellationToken ct) =>
        await terceros.ObtenerAsync(id, ct) ?? throw new RecursoNoEncontradoException(Recurso, id);
}
