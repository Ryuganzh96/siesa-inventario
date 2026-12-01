using Microsoft.AspNetCore.Mvc;
using SiesaInventario.Aplicacion.Compras;
using SiesaInventario.Aplicacion.Ventas;
using SiesaInventario.Dominio.Compras;
using SiesaInventario.Dominio.Ventas;

namespace SiesaInventario.Api.Controllers;

[Route("api/compras")]
public sealed class ComprasController(ServicioCompras servicio) : ControladorDocumentos<Compra, LineaCompra>(servicio);

[Route("api/ventas")]
public sealed class VentasController(ServicioVentas servicio) : ControladorDocumentos<Venta, LineaVenta>(servicio);
