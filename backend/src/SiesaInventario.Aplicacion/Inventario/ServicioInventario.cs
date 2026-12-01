using SiesaInventario.Aplicacion.Abstracciones;

namespace SiesaInventario.Aplicacion.Inventario;

/// <summary>Consultas generales del estado del inventario.</summary>
public sealed class ServicioInventario(IConsultasInventario consultas)
{
    public Task<ResumenInventarioRespuesta> ResumenAsync(CancellationToken ct) => consultas.ResumenAsync(ct);
}
