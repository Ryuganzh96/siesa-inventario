using SiesaInventario.Aplicacion.Inventario;

namespace SiesaInventario.Aplicacion.Abstracciones;

/// <summary>
/// Consultas de solo lectura (lado de lectura): proyectan directamente a DTOs sin cargar
/// entidades ni rastrear cambios.
/// </summary>
public interface IConsultasInventario
{
    Task<IReadOnlyList<MovimientoKardexRespuesta>> KardexAsync(int productoId, CancellationToken ct);

    Task<ResumenInventarioRespuesta> ResumenAsync(CancellationToken ct);
}
