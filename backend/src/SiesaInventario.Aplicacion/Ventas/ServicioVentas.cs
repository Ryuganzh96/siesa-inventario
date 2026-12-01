using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Documentos;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Terceros;
using SiesaInventario.Dominio.Ventas;

namespace SiesaInventario.Aplicacion.Ventas;

/// <summary>Casos de uso de ventas a clientes.</summary>
public sealed class ServicioVentas(
    IRepositorioDocumentos<Venta> ventas,
    IRepositorioProductos productos,
    IRepositorioTerceros terceros,
    IGeneradorConsecutivos consecutivos,
    IUnidadDeTrabajo unidadDeTrabajo,
    IReloj reloj)
    : ServicioDocumentos<Venta, LineaVenta>(ventas, productos, terceros, consecutivos, unidadDeTrabajo, reloj)
{
    protected override TipoDocumento Tipo => TipoDocumento.Venta;

    protected override string Recurso => "una venta";

    protected override void ValidarRolTercero(Tercero tercero) => tercero.AsegurarEsCliente();

    protected override LineaVenta CrearLinea(LineaDocumentoSolicitud linea) =>
        new(linea.ProductoId, linea.Cantidad, linea.ValorUnitario);

    protected override Venta CrearDocumento(int terceroId, string? observaciones, IEnumerable<LineaVenta> lineas, DateTime fecha) =>
        new(terceroId, observaciones, lineas, fecha);

    protected override decimal? CostoDeLinea(LineaVenta linea) => linea.CostoUnitario;

    protected override decimal? UtilidadDe(Venta venta) => venta.Utilidad;
}
