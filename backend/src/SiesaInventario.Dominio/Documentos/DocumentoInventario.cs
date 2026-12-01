using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Inventario;
using SiesaInventario.Dominio.Productos;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Dominio.Documentos;

/// <summary>
/// Base de los documentos que mueven inventario (compras y ventas).
/// Implementa la máquina de estados Borrador → Confirmado → Anulado (patrón Template Method):
/// la base controla las transiciones y cada documento define su efecto sobre el inventario.
/// </summary>
public abstract class DocumentoInventario<TLinea> : EntidadBase where TLinea : LineaDocumento
{
    public const int LongitudObservaciones = 500;

    private readonly List<TLinea> _lineas = [];
    private readonly List<MovimientoInventario> _movimientos = [];

    public string? Numero { get; private set; }
    public int TerceroId { get; private set; }
    public Tercero? Tercero { get; private set; }
    public EstadoDocumento Estado { get; private set; } = EstadoDocumento.Borrador;
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaConfirmacion { get; private set; }
    public DateTime? FechaAnulacion { get; private set; }
    public string? Observaciones { get; private set; }
    public decimal Total { get; private set; }

    public IReadOnlyCollection<TLinea> Lineas => _lineas.AsReadOnly();
    public IReadOnlyCollection<MovimientoInventario> Movimientos => _movimientos.AsReadOnly();

    /// <summary>Nombre del documento para los mensajes al usuario ("compra", "venta").</summary>
    protected abstract string NombreDocumento { get; }

    protected DocumentoInventario() { }

    protected DocumentoInventario(int terceroId, string? observaciones, IEnumerable<TLinea> lineas, DateTime fechaCreacion)
    {
        FechaCreacion = fechaCreacion;
        AsignarContenido(terceroId, observaciones, lineas);
    }

    /// <summary>Reemplaza encabezado y líneas. Solo se permite en borrador.</summary>
    public void Actualizar(int terceroId, string? observaciones, IEnumerable<TLinea> lineas)
    {
        AsegurarEstado(EstadoDocumento.Borrador, "modificarse");
        AsignarContenido(terceroId, observaciones, lineas);
    }

    /// <summary>Verifica que el documento pueda eliminarse físicamente (solo borradores).</summary>
    public void AsegurarEliminable() => AsegurarEstado(EstadoDocumento.Borrador, "eliminarse");

    /// <summary>
    /// Confirma el documento: asigna el consecutivo y aplica su efecto sobre el inventario.
    /// <paramref name="productos"/> debe contener todos los productos de las líneas.
    /// </summary>
    public void Confirmar(string numero, IReadOnlyDictionary<int, Producto> productos, DateTime fecha)
    {
        AsegurarEstado(EstadoDocumento.Borrador, "confirmarse");
        if (_lineas.Count == 0)
            throw new ExcepcionDominio($"La {NombreDocumento} debe tener al menos una línea para confirmarse.");

        foreach (var linea in _lineas)
            ObtenerProducto(productos, linea.ProductoId).AsegurarActivo();

        AplicarConfirmacion(productos, fecha);

        Numero = Guardas.TextoObligatorio(numero, "número", 20);
        Estado = EstadoDocumento.Confirmado;
        FechaConfirmacion = fecha;
    }

    /// <summary>Anula un documento confirmado generando movimientos de reversión.</summary>
    public void Anular(IReadOnlyDictionary<int, Producto> productos, DateTime fecha)
    {
        AsegurarEstado(EstadoDocumento.Confirmado, "anularse");

        AplicarAnulacion(productos, fecha);

        Estado = EstadoDocumento.Anulado;
        FechaAnulacion = fecha;
    }

    /// <summary>Efecto de la confirmación sobre el inventario. Debe validar todo antes de modificar.</summary>
    protected abstract void AplicarConfirmacion(IReadOnlyDictionary<int, Producto> productos, DateTime fecha);

    /// <summary>Efecto de la anulación sobre el inventario. Debe validar todo antes de modificar.</summary>
    protected abstract void AplicarAnulacion(IReadOnlyDictionary<int, Producto> productos, DateTime fecha);

    protected void AgregarMovimiento(Producto producto, TipoMovimiento tipo, decimal cantidad, decimal costoUnitario, DateTime fecha) =>
        _movimientos.Add(MovimientoInventario.Registrar(producto, tipo, cantidad, costoUnitario, fecha));

    protected static Producto ObtenerProducto(IReadOnlyDictionary<int, Producto> productos, int productoId) =>
        productos.TryGetValue(productoId, out var producto)
            ? producto
            : throw new ExcepcionDominio($"El producto con id {productoId} no existe.");

    private void AsignarContenido(int terceroId, string? observaciones, IEnumerable<TLinea> lineas)
    {
        if (terceroId <= 0)
            throw new ExcepcionDominio($"La {NombreDocumento} debe indicar un tercero.");

        var nuevasLineas = lineas.ToList();
        if (nuevasLineas.Count == 0)
            throw new ExcepcionDominio($"La {NombreDocumento} debe tener al menos una línea.");

        var productoRepetido = nuevasLineas.GroupBy(l => l.ProductoId).FirstOrDefault(g => g.Count() > 1);
        if (productoRepetido is not null)
            throw new ExcepcionDominio(
                $"El producto con id {productoRepetido.Key} está repetido; use una sola línea con la cantidad total.");

        TerceroId = terceroId;
        Observaciones = Guardas.TextoOpcional(observaciones, "observaciones", LongitudObservaciones);
        _lineas.Clear();
        _lineas.AddRange(nuevasLineas);
        Total = nuevasLineas.Sum(l => l.Subtotal);
    }

    private void AsegurarEstado(EstadoDocumento esperado, string accion)
    {
        if (Estado != esperado)
            throw new ExcepcionDominio(
                $"La {NombreDocumento} {Numero ?? $"#{Id}"} está en estado {Estado} y no puede {accion}.");
    }
}
