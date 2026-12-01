using Microsoft.EntityFrameworkCore;
using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Dominio.Productos;
using SiesaInventario.Infraestructura.Persistencia;

namespace SiesaInventario.Infraestructura.Repositorios;

internal sealed class RepositorioProductos(InventarioDbContext contexto) : IRepositorioProductos
{
    public Task<Producto?> ObtenerAsync(int id, CancellationToken ct) =>
        contexto.Productos.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Producto>> ListarAsync(string? buscar, bool soloActivos, CancellationToken ct)
    {
        var consulta = contexto.Productos.AsNoTracking();
        if (soloActivos)
            consulta = consulta.Where(p => p.Activo);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";
            consulta = consulta.Where(p => EF.Functions.ILike(p.Codigo, patron) || EF.Functions.ILike(p.Nombre, patron));
        }
        return await consulta.OrderBy(p => p.Codigo).ToListAsync(ct);
    }

    public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken ct) =>
        contexto.Productos.AnyAsync(p => p.Codigo == codigo, ct);

    public async Task<IReadOnlyDictionary<int, Producto>> ObtenerVariosAsync(IEnumerable<int> ids, CancellationToken ct)
    {
        var lista = ids.ToArray();
        return await contexto.Productos.Where(p => lista.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);
    }

    public async Task<IReadOnlyDictionary<int, Producto>> ObtenerParaActualizarAsync(IEnumerable<int> ids, CancellationToken ct)
    {
        var lista = ids.Distinct().Order().ToArray();

        // Bloqueo pesimista en orden de id: dos transacciones que tocan los mismos productos
        // esperan su turno en el mismo orden, por lo que no pueden interbloquearse.
        await contexto.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT 1 FROM productos WHERE id = ANY({lista}) ORDER BY id FOR UPDATE", ct);

        // Con la fila ya bloqueada, esta lectura obtiene la existencia más reciente (READ COMMITTED).
        return await contexto.Productos.Where(p => lista.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);
    }

    public void Agregar(Producto producto) => contexto.Productos.Add(producto);
}
