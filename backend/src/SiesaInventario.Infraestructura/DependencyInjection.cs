using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Dominio.Compras;
using SiesaInventario.Dominio.Ventas;
using SiesaInventario.Infraestructura.Persistencia;
using SiesaInventario.Infraestructura.Repositorios;

namespace SiesaInventario.Infraestructura;

public static class DependencyInjection
{
    public const string NombreCadenaConexion = "Inventario";

    public static IServiceCollection AgregarInfraestructura(this IServiceCollection servicios, IConfiguration configuracion)
    {
        var cadena = configuracion.GetConnectionString(NombreCadenaConexion)
            ?? throw new InvalidOperationException($"Falta la cadena de conexión '{NombreCadenaConexion}'.");

        servicios.AddDbContext<InventarioDbContext>(opciones => opciones
            .UseNpgsql(cadena, npgsql => npgsql.MigrationsHistoryTable("__historial_migraciones"))
            .UseSnakeCaseNamingConvention());

        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        servicios.AddScoped<IGeneradorConsecutivos, GeneradorConsecutivos>();
        servicios.AddSingleton<IReloj, RelojSistema>();

        servicios.AddScoped<IRepositorioProductos, RepositorioProductos>();
        servicios.AddScoped<IRepositorioTerceros, RepositorioTerceros>();
        servicios.AddScoped<IRepositorioDocumentos<Compra>, RepositorioDocumentos<Compra, LineaCompra>>();
        servicios.AddScoped<IRepositorioDocumentos<Venta>, RepositorioDocumentos<Venta, LineaVenta>>();
        servicios.AddScoped<IConsultasInventario, ConsultasInventario>();

        return servicios;
    }
}
