using SiesaInventario.Aplicacion.Terceros;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Aplicacion.Abstracciones;

public interface IRepositorioTerceros
{
    Task<Tercero?> ObtenerAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<Tercero>> ListarAsync(RolTercero? rol, string? buscar, CancellationToken ct);

    Task<bool> ExisteIdentificacionAsync(string identificacion, CancellationToken ct);

    void Agregar(Tercero tercero);
}
