using Microsoft.EntityFrameworkCore;
using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Terceros;
using SiesaInventario.Dominio.Terceros;
using SiesaInventario.Infraestructura.Persistencia;

namespace SiesaInventario.Infraestructura.Repositorios;

internal sealed class RepositorioTerceros(InventarioDbContext contexto) : IRepositorioTerceros
{
    public Task<Tercero?> ObtenerAsync(int id, CancellationToken ct) =>
        contexto.Terceros.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<Tercero>> ListarAsync(RolTercero? rol, string? buscar, CancellationToken ct)
    {
        var consulta = contexto.Terceros.AsNoTracking();
        consulta = rol switch
        {
            RolTercero.Cliente => consulta.Where(t => t.EsCliente),
            RolTercero.Proveedor => consulta.Where(t => t.EsProveedor),
            _ => consulta
        };
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";
            consulta = consulta.Where(t => EF.Functions.ILike(t.Nombre, patron) || EF.Functions.ILike(t.Identificacion, patron));
        }
        return await consulta.OrderBy(t => t.Nombre).ToListAsync(ct);
    }

    public Task<bool> ExisteIdentificacionAsync(string identificacion, CancellationToken ct) =>
        contexto.Terceros.AnyAsync(t => t.Identificacion == identificacion, ct);

    public void Agregar(Tercero tercero) => contexto.Terceros.Add(tercero);
}
