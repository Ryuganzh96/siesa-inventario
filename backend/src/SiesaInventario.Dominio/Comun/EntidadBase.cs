namespace SiesaInventario.Dominio.Comun;

/// <summary>
/// Base de todas las entidades persistentes: identidad numérica asignada por la base de datos.
/// </summary>
public abstract class EntidadBase
{
    public int Id { get; protected set; }
}
