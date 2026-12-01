using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Aplicacion.Abstracciones;

public interface IRepositorioProductos
{
    Task<Producto?> ObtenerAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<Producto>> ListarAsync(string? buscar, bool soloActivos, CancellationToken ct);

    Task<bool> ExisteCodigoAsync(string codigo, CancellationToken ct);

    Task<IReadOnlyDictionary<int, Producto>> ObtenerVariosAsync(IEnumerable<int> ids, CancellationToken ct);

    /// <summary>
    /// Bloquea las filas de los productos (en orden de id, para evitar interbloqueos) hasta el fin
    /// de la transacción actual y los devuelve con su estado más reciente.
    /// </summary>
    Task<IReadOnlyDictionary<int, Producto>> ObtenerParaActualizarAsync(IEnumerable<int> ids, CancellationToken ct);

    void Agregar(Producto producto);
}
