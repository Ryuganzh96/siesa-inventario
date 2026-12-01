namespace SiesaInventario.Dominio.Comun;

/// <summary>
/// Validaciones reutilizables para proteger las invariantes de las entidades.
/// </summary>
public static class Guardas
{
    public static string TextoObligatorio(string? valor, string campo, int longitudMaxima)
    {
        var texto = valor?.Trim();
        if (string.IsNullOrEmpty(texto))
            throw new ExcepcionDominio($"El campo {campo} es obligatorio.");
        if (texto.Length > longitudMaxima)
            throw new ExcepcionDominio($"El campo {campo} admite máximo {longitudMaxima} caracteres.");
        return texto;
    }

    public static string? TextoOpcional(string? valor, string campo, int longitudMaxima)
    {
        var texto = valor?.Trim();
        if (string.IsNullOrEmpty(texto))
            return null;
        if (texto.Length > longitudMaxima)
            throw new ExcepcionDominio($"El campo {campo} admite máximo {longitudMaxima} caracteres.");
        return texto;
    }

    public static decimal NoNegativo(decimal valor, string campo)
    {
        if (valor < 0)
            throw new ExcepcionDominio($"El campo {campo} no puede ser negativo.");
        return valor;
    }

    public static decimal Positivo(decimal valor, string campo)
    {
        if (valor <= 0)
            throw new ExcepcionDominio($"El campo {campo} debe ser mayor que cero.");
        return valor;
    }
}
