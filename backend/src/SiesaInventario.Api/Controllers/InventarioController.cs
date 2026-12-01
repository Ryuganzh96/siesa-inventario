using Microsoft.AspNetCore.Mvc;
using SiesaInventario.Aplicacion.Inventario;

namespace SiesaInventario.Api.Controllers;

[ApiController]
[Route("api/inventario")]
public sealed class InventarioController(ServicioInventario servicio) : ControllerBase
{
    [HttpGet("resumen")]
    public Task<ResumenInventarioRespuesta> Resumen(CancellationToken ct) => servicio.ResumenAsync(ct);
}
