namespace SiesaInventario.Dominio.Comun;

/// <summary>
/// Se lanza cuando una operación viola una regla de negocio. El mensaje se muestra al usuario.
/// </summary>
public sealed class ExcepcionDominio(string mensaje) : Exception(mensaje);
