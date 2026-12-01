namespace SiesaInventario.Dominio.Comun;

/// <summary>
/// Política única de redondeo para valores monetarios y costos.
/// </summary>
public static class Redondeo
{
    public const int DecimalesCosto = 4;
    public const int DecimalesValor = 2;

    public static decimal Costo(decimal valor) =>
        Math.Round(valor, DecimalesCosto, MidpointRounding.AwayFromZero);

    public static decimal Valor(decimal valor) =>
        Math.Round(valor, DecimalesValor, MidpointRounding.AwayFromZero);
}
