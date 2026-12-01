using Microsoft.AspNetCore.Mvc;
using SiesaInventario.Aplicacion.Documentos;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Api.Controllers;

/// <summary>Endpoints comunes de compras y ventas; cada controlador concreto define la ruta.</summary>
[ApiController]
public abstract class ControladorDocumentos<TDocumento, TLinea>(ServicioDocumentos<TDocumento, TLinea> servicio) : ControllerBase
    where TDocumento : DocumentoInventario<TLinea>
    where TLinea : LineaDocumento
{
    [HttpGet]
    public Task<IReadOnlyList<DocumentoResumenRespuesta>> Listar([FromQuery] EstadoDocumento? estado, CancellationToken ct) =>
        servicio.ListarAsync(estado, ct);

    [HttpGet("{id:int}")]
    public Task<DocumentoRespuesta> Obtener(int id, CancellationToken ct) => servicio.ObtenerAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<DocumentoRespuesta>> Crear(GuardarDocumentoSolicitud solicitud, CancellationToken ct)
    {
        var documento = await servicio.CrearAsync(solicitud, ct);
        return CreatedAtAction(nameof(Obtener), new { id = documento.Id }, documento);
    }

    [HttpPut("{id:int}")]
    public Task<DocumentoRespuesta> Actualizar(int id, GuardarDocumentoSolicitud solicitud, CancellationToken ct) =>
        servicio.ActualizarAsync(id, solicitud, ct);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await servicio.EliminarAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/confirmar")]
    public Task<DocumentoRespuesta> Confirmar(int id, CancellationToken ct) => servicio.ConfirmarAsync(id, ct);

    [HttpPost("{id:int}/anular")]
    public Task<DocumentoRespuesta> Anular(int id, CancellationToken ct) => servicio.AnularAsync(id, ct);
}
