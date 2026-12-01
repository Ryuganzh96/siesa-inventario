using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SiesaInventario.Aplicacion.Excepciones;
using SiesaInventario.Dominio.Comun;

namespace SiesaInventario.Api.Errores;

/// <summary>
/// Traduce las excepciones de dominio y aplicación a respuestas ProblemDetails (RFC 9457).
/// Los errores no controlados se registran y se responden sin exponer detalles internos.
/// </summary>
internal sealed class ManejadorExcepciones(IProblemDetailsService problemDetails, ILogger<ManejadorExcepciones> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken ct)
    {
        var (estado, titulo, detalle) = excepcion switch
        {
            ExcepcionDominio e => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio no cumplida", e.Message),
            RecursoNoEncontradoException e => (StatusCodes.Status404NotFound, "Recurso no encontrado", e.Message),
            ConflictoException e => (StatusCodes.Status409Conflict, "Conflicto con datos existentes", e.Message),
            _ => (StatusCodes.Status500InternalServerError, "Error inesperado", "Ocurrió un error inesperado. Intente de nuevo.")
        };

        if (estado == StatusCodes.Status500InternalServerError)
            logger.LogError(excepcion, "Error no controlado en {Ruta}", contexto.Request.Path);

        contexto.Response.StatusCode = estado;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            Exception = excepcion,
            ProblemDetails = new ProblemDetails { Status = estado, Title = titulo, Detail = detalle }
        });
    }
}
