using Microsoft.EntityFrameworkCore;
using Npgsql;
using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Excepciones;
using SiesaInventario.Dominio.Comun;

namespace SiesaInventario.Infraestructura.Persistencia;

/// <summary>
/// Unidad de trabajo sobre EF Core. Traduce las violaciones de restricciones de PostgreSQL a
/// excepciones de la aplicación para que la API no dependa de Npgsql.
/// </summary>
internal sealed class UnidadDeTrabajo(InventarioDbContext contexto) : IUnidadDeTrabajo
{
    private const string ViolacionUnicidad = "23505";
    private const string ViolacionCheck = "23514";
    private const string ViolacionLlaveForanea = "23503";

    public async Task GuardarCambiosAsync(CancellationToken ct)
    {
        try
        {
            await contexto.SaveChangesAsync(ct);
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException pg)
        {
            throw pg.SqlState switch
            {
                ViolacionUnicidad => new ConflictoException("Ya existe un registro con esos datos únicos."),
                ViolacionCheck => new ExcepcionDominio($"La operación viola una regla de integridad ({pg.ConstraintName})."),
                ViolacionLlaveForanea => new ExcepcionDominio("El registro está referenciado por otros datos."),
                _ => error
            };
        }
    }

    public async Task EjecutarEnTransaccionAsync(Func<Task> accion, CancellationToken ct)
    {
        if (contexto.Database.CurrentTransaction is not null)
        {
            await accion();
            return;
        }

        await using var transaccion = await contexto.Database.BeginTransactionAsync(ct);
        try
        {
            await accion();
            await transaccion.CommitAsync(ct);
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None);
            // Las entidades en memoria pueden haber quedado modificadas: se descartan.
            contexto.ChangeTracker.Clear();
            throw;
        }
    }
}
