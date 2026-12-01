using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Aplicacion.Abstracciones;

/// <summary>Repositorio genérico para compras y ventas.</summary>
public interface IRepositorioDocumentos<TDocumento> where TDocumento : class
{
    /// <summary>Obtiene el documento con tercero y líneas (con su producto).</summary>
    Task<TDocumento?> ObtenerAsync(int id, CancellationToken ct);

    /// <summary>Bloquea la fila del documento hasta el fin de la transacción y lo carga con sus líneas.</summary>
    Task<TDocumento?> ObtenerParaActualizarAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<TDocumento>> ListarAsync(EstadoDocumento? estado, CancellationToken ct);

    void Agregar(TDocumento documento);

    void Eliminar(TDocumento documento);
}
