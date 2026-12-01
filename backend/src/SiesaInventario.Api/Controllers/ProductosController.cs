using Microsoft.AspNetCore.Mvc;
using SiesaInventario.Aplicacion.Inventario;
using SiesaInventario.Aplicacion.Productos;

namespace SiesaInventario.Api.Controllers;

[ApiController]
[Route("api/productos")]
public sealed class ProductosController(ServicioProductos servicio) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ProductoRespuesta>> Listar([FromQuery] string? buscar, [FromQuery] bool soloActivos, CancellationToken ct) =>
        servicio.ListarAsync(buscar, soloActivos, ct);

    [HttpGet("{id:int}")]
    public Task<ProductoRespuesta> Obtener(int id, CancellationToken ct) => servicio.ObtenerAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<ProductoRespuesta>> Crear(CrearProductoSolicitud solicitud, CancellationToken ct)
    {
        var producto = await servicio.CrearAsync(solicitud, ct);
        return CreatedAtAction(nameof(Obtener), new { id = producto.Id }, producto);
    }

    [HttpPut("{id:int}")]
    public Task<ProductoRespuesta> Actualizar(int id, ActualizarProductoSolicitud solicitud, CancellationToken ct) =>
        servicio.ActualizarAsync(id, solicitud, ct);

    [HttpPost("{id:int}/inactivar")]
    public Task<ProductoRespuesta> Inactivar(int id, CancellationToken ct) => servicio.CambiarEstadoAsync(id, activo: false, ct);

    [HttpPost("{id:int}/activar")]
    public Task<ProductoRespuesta> Activar(int id, CancellationToken ct) => servicio.CambiarEstadoAsync(id, activo: true, ct);

    [HttpGet("{id:int}/kardex")]
    public Task<KardexRespuesta> Kardex(int id, CancellationToken ct) => servicio.KardexAsync(id, ct);
}
