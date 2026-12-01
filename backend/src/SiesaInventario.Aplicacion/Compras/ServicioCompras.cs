using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Documentos;
using SiesaInventario.Dominio.Compras;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Aplicacion.Compras;

/// <summary>Casos de uso de compras a proveedores.</summary>
public sealed class ServicioCompras(
    IRepositorioDocumentos<Compra> compras,
    IRepositorioProductos productos,
    IRepositorioTerceros terceros,
    IGeneradorConsecutivos consecutivos,
    IUnidadDeTrabajo unidadDeTrabajo,
    IReloj reloj)
    : ServicioDocumentos<Compra, LineaCompra>(compras, productos, terceros, consecutivos, unidadDeTrabajo, reloj)
{
    protected override TipoDocumento Tipo => TipoDocumento.Compra;

    protected override string Recurso => "una compra";

    protected override void ValidarRolTercero(Tercero tercero) => tercero.AsegurarEsProveedor();

    protected override LineaCompra CrearLinea(LineaDocumentoSolicitud linea) =>
        new(linea.ProductoId, linea.Cantidad, linea.ValorUnitario);

    protected override Compra CrearDocumento(int terceroId, string? observaciones, IEnumerable<LineaCompra> lineas, DateTime fecha) =>
        new(terceroId, observaciones, lineas, fecha);
}
