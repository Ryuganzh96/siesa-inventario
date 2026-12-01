using System.ComponentModel.DataAnnotations;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Aplicacion.Documentos;

/// <summary>
/// Datos para crear o editar una compra o una venta. En compras el valor unitario es el costo;
/// en ventas es el precio de venta.
/// </summary>
public sealed record GuardarDocumentoSolicitud(
    int TerceroId,
    string? Observaciones,
    [Required, MinLength(1, ErrorMessage = "El documento debe tener al menos una línea.")]
    IReadOnlyList<LineaDocumentoSolicitud> Lineas);

public sealed record LineaDocumentoSolicitud(int ProductoId, decimal Cantidad, decimal ValorUnitario);

public sealed record DocumentoRespuesta(
    int Id,
    string? Numero,
    int TerceroId,
    string TerceroNombre,
    EstadoDocumento Estado,
    DateTime FechaCreacion,
    DateTime? FechaConfirmacion,
    DateTime? FechaAnulacion,
    string? Observaciones,
    decimal Total,
    decimal? Utilidad,
    IReadOnlyList<LineaDocumentoRespuesta> Lineas);

public sealed record LineaDocumentoRespuesta(
    int Id,
    int ProductoId,
    string ProductoCodigo,
    string ProductoNombre,
    decimal Cantidad,
    decimal ValorUnitario,
    decimal? CostoUnitario,
    decimal Subtotal);

public sealed record DocumentoResumenRespuesta(
    int Id,
    string? Numero,
    string TerceroNombre,
    EstadoDocumento Estado,
    DateTime FechaCreacion,
    DateTime? FechaConfirmacion,
    decimal Total);
