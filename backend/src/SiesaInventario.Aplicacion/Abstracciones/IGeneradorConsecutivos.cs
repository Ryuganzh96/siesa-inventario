using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Aplicacion.Abstracciones;

/// <summary>
/// Entrega el siguiente consecutivo de un tipo de documento. Debe invocarse dentro de la
/// transacción de confirmación para que un fallo no consuma el número (consecutivos sin huecos).
/// </summary>
public interface IGeneradorConsecutivos
{
    Task<string> SiguienteAsync(TipoDocumento tipo, CancellationToken ct);
}
