namespace SiesaInventario.Aplicacion.Excepciones;

/// <summary>La operación choca con datos existentes, p. ej. un código repetido (HTTP 409).</summary>
public sealed class ConflictoException(string mensaje) : Exception(mensaje);
