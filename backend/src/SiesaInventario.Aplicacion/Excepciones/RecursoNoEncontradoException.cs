namespace SiesaInventario.Aplicacion.Excepciones;

/// <summary>El recurso solicitado no existe (HTTP 404).</summary>
public sealed class RecursoNoEncontradoException(string recurso, object id)
    : Exception($"No existe {recurso} con id {id}.");
