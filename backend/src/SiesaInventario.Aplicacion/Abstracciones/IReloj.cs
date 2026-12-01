namespace SiesaInventario.Aplicacion.Abstracciones;

/// <summary>Fuente de la fecha actual (UTC), abstraída para poder controlarla en pruebas.</summary>
public interface IReloj
{
    DateTime Ahora { get; }
}
