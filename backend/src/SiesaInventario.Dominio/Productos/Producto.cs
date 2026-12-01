using SiesaInventario.Dominio.Comun;

namespace SiesaInventario.Dominio.Productos;

/// <summary>
/// Artículo inventariable valorizado por costo promedio ponderado.
/// La existencia y el costo solo cambian a través de los documentos de inventario
/// (métodos internos), nunca por edición directa.
/// </summary>
public sealed class Producto : EntidadBase
{
    public const int LongitudCodigo = 30;
    public const int LongitudNombre = 150;
    public const int LongitudUnidadMedida = 10;

    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string UnidadMedida { get; private set; } = string.Empty;
    public decimal PrecioVenta { get; private set; }
    public decimal StockMinimo { get; private set; }
    public decimal Existencia { get; private set; }
    public decimal CostoPromedio { get; private set; }
    public bool Activo { get; private set; } = true;

    public decimal ValorInventario => Redondeo.Valor(Existencia * CostoPromedio);
    public bool BajoStockMinimo => Activo && Existencia < StockMinimo;

    private Producto() { }

    public Producto(string codigo, string nombre, string unidadMedida, decimal precioVenta, decimal stockMinimo)
    {
        Codigo = NormalizarCodigo(codigo);
        Actualizar(nombre, unidadMedida, precioVenta, stockMinimo);
    }

    public static string NormalizarCodigo(string? codigo) =>
        Guardas.TextoObligatorio(codigo, "código", LongitudCodigo).ToUpperInvariant();

    public void Actualizar(string nombre, string unidadMedida, decimal precioVenta, decimal stockMinimo)
    {
        Nombre = Guardas.TextoObligatorio(nombre, "nombre", LongitudNombre);
        UnidadMedida = Guardas.TextoObligatorio(unidadMedida, "unidad de medida", LongitudUnidadMedida).ToUpperInvariant();
        PrecioVenta = Guardas.NoNegativo(precioVenta, "precio de venta");
        StockMinimo = Guardas.NoNegativo(stockMinimo, "stock mínimo");
    }

    public void Inactivar() => Activo = false;

    public void Activar() => Activo = true;

    public void AsegurarActivo()
    {
        if (!Activo)
            throw new ExcepcionDominio($"El producto {Codigo} está inactivo y no puede usarse en documentos.");
    }

    /// <summary>Entrada de mercancía: recalcula el costo promedio ponderado.</summary>
    internal void RegistrarEntrada(decimal cantidad, decimal costoUnitario)
    {
        Guardas.Positivo(cantidad, "cantidad");
        Guardas.NoNegativo(costoUnitario, "costo unitario");

        var nuevaExistencia = Existencia + cantidad;
        var nuevoValor = Existencia * CostoPromedio + cantidad * costoUnitario;

        CostoPromedio = Redondeo.Costo(nuevoValor / nuevaExistencia);
        Existencia = nuevaExistencia;
    }

    /// <summary>Verifica que haya existencia suficiente para retirar la cantidad.</summary>
    internal void ValidarSalida(decimal cantidad)
    {
        Guardas.Positivo(cantidad, "cantidad");
        if (Existencia < cantidad)
            throw new ExcepcionDominio(
                $"Existencia insuficiente para {Codigo}: disponible {Existencia:0.##}, solicitado {cantidad:0.##}.");
    }

    /// <summary>Salida de mercancía al costo promedio vigente (no altera el costo).</summary>
    internal void RegistrarSalida(decimal cantidad)
    {
        ValidarSalida(cantidad);
        Existencia -= cantidad;
    }

    /// <summary>
    /// Verifica que una entrada pueda revertirse: debe haber existencia suficiente y el valor
    /// del inventario resultante no puede ser negativo.
    /// </summary>
    internal void ValidarReversionEntrada(decimal cantidad, decimal costoUnitario)
    {
        if (Existencia < cantidad)
            throw new ExcepcionDominio(
                $"No se puede revertir la entrada de {Codigo}: existencia actual {Existencia:0.##}, " +
                $"se requieren {cantidad:0.##}. Parte de la mercancía ya fue vendida.");

        var valorResultante = Existencia * CostoPromedio - cantidad * costoUnitario;
        if (Existencia > cantidad && valorResultante < 0)
            throw new ExcepcionDominio(
                $"No se puede revertir la entrada de {Codigo}: el valor del inventario quedaría negativo.");
    }

    /// <summary>Retira una entrada previa a su costo original y recalcula el costo promedio.</summary>
    internal void RevertirEntrada(decimal cantidad, decimal costoUnitario)
    {
        ValidarReversionEntrada(cantidad, costoUnitario);

        var nuevaExistencia = Existencia - cantidad;
        var nuevoValor = Existencia * CostoPromedio - cantidad * costoUnitario;

        CostoPromedio = nuevaExistencia == 0 ? 0 : Redondeo.Costo(nuevoValor / nuevaExistencia);
        Existencia = nuevaExistencia;
    }

    /// <summary>Reingresa una salida previa al costo con el que salió.</summary>
    internal void RevertirSalida(decimal cantidad, decimal costoUnitario) =>
        RegistrarEntrada(cantidad, costoUnitario);
}
