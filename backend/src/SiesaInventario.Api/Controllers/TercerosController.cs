using Microsoft.AspNetCore.Mvc;
using SiesaInventario.Aplicacion.Terceros;

namespace SiesaInventario.Api.Controllers;

[ApiController]
[Route("api/terceros")]
public sealed class TercerosController(ServicioTerceros servicio) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<TerceroRespuesta>> Listar([FromQuery] RolTercero? rol, [FromQuery] string? buscar, CancellationToken ct) =>
        servicio.ListarAsync(rol, buscar, ct);

    [HttpGet("{id:int}")]
    public Task<TerceroRespuesta> Obtener(int id, CancellationToken ct) => servicio.ObtenerAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<TerceroRespuesta>> Crear(GuardarTerceroSolicitud solicitud, CancellationToken ct)
    {
        var tercero = await servicio.CrearAsync(solicitud, ct);
        return CreatedAtAction(nameof(Obtener), new { id = tercero.Id }, tercero);
    }

    [HttpPut("{id:int}")]
    public Task<TerceroRespuesta> Actualizar(int id, GuardarTerceroSolicitud solicitud, CancellationToken ct) =>
        servicio.ActualizarAsync(id, solicitud, ct);
}
