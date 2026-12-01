using Microsoft.EntityFrameworkCore;
using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Infraestructura.Persistencia;

namespace SiesaInventario.Infraestructura.Repositorios;

/// <summary>Repositorio genérico de compras y ventas.</summary>
internal sealed class RepositorioDocumentos<TDocumento, TLinea>(InventarioDbContext contexto) : IRepositorioDocumentos<TDocumento>
    where TDocumento : DocumentoInventario<TLinea>
    where TLinea : LineaDocumento
{
    private DbSet<TDocumento> Documentos => contexto.Set<TDocumento>();

    public Task<TDocumento?> ObtenerAsync(int id, CancellationToken ct) =>
        Documentos
            .Include(d => d.Tercero)
            .Include(d => d.Lineas).ThenInclude(l => l.Producto)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<TDocumento?> ObtenerParaActualizarAsync(int id, CancellationToken ct)
    {
        // El nombre de la tabla sale del modelo de EF (nunca de la entrada del usuario);
        // el id sí viaja como parámetro.
        var tabla = contexto.Model.FindEntityType(typeof(TDocumento))!.GetTableName();
        var sql = "SELECT 1 FROM \"" + tabla + "\" WHERE id = {0} FOR UPDATE";
        await contexto.Database.ExecuteSqlRawAsync(sql, [id], ct);

        return await Documentos.Include(d => d.Lineas).FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public async Task<IReadOnlyList<TDocumento>> ListarAsync(EstadoDocumento? estado, CancellationToken ct)
    {
        var consulta = Documentos.AsNoTracking().Include(d => d.Tercero).AsQueryable();
        if (estado is not null)
            consulta = consulta.Where(d => d.Estado == estado);
        return await consulta.OrderByDescending(d => d.Id).ToListAsync(ct);
    }

    public void Agregar(TDocumento documento) => Documentos.Add(documento);

    public void Eliminar(TDocumento documento) => Documentos.Remove(documento);
}
