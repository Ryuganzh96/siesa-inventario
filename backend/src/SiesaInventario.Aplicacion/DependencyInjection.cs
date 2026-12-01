using Microsoft.Extensions.DependencyInjection;
using SiesaInventario.Aplicacion.Compras;
using SiesaInventario.Aplicacion.Inventario;
using SiesaInventario.Aplicacion.Productos;
using SiesaInventario.Aplicacion.Terceros;
using SiesaInventario.Aplicacion.Ventas;

namespace SiesaInventario.Aplicacion;

public static class DependencyInjection
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<ServicioProductos>();
        servicios.AddScoped<ServicioTerceros>();
        servicios.AddScoped<ServicioCompras>();
        servicios.AddScoped<ServicioVentas>();
        servicios.AddScoped<ServicioInventario>();
        return servicios;
    }
}
