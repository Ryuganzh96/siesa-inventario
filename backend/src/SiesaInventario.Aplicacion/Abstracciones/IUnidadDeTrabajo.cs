namespace SiesaInventario.Aplicacion.Abstracciones;

/// <summary>Confirma los cambios pendientes y delimita transacciones.</summary>
public interface IUnidadDeTrabajo
{
    Task GuardarCambiosAsync(CancellationToken ct);

    /// <summary>Ejecuta la acción dentro de una transacción; si falla, revierte todo.</summary>
    Task EjecutarEnTransaccionAsync(Func<Task> accion, CancellationToken ct);
}
