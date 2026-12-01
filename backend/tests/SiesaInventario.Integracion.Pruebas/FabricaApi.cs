using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SiesaInventario.Infraestructura.Persistencia;

namespace SiesaInventario.Integracion.Pruebas;

/// <summary>
/// Levanta la API completa contra una base PostgreSQL de pruebas que se recrea en cada ejecución.
/// La cadena se puede cambiar con la variable de entorno PRUEBAS_CADENA_CONEXION.
/// </summary>
public sealed class FabricaApi : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly string CadenaConexion =
        Environment.GetEnvironmentVariable("PRUEBAS_CADENA_CONEXION")
        ?? "Host=localhost;Port=5432;Database=siesa_inventario_pruebas;Username=postgres;Password=1234";

    public FabricaApi()
    {
        // Variables de entorno: se leen antes de que Program registre los servicios.
        Environment.SetEnvironmentVariable("ConnectionStrings__Inventario", CadenaConexion);
        Environment.SetEnvironmentVariable("BaseDatos__AplicarMigraciones", "true");
        Environment.SetEnvironmentVariable("BaseDatos__SembrarDatosDeEjemplo", "false");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Pruebas");

    public async Task InitializeAsync()
    {
        var opciones = new DbContextOptionsBuilder<InventarioDbContext>()
            .UseNpgsql(CadenaConexion).UseSnakeCaseNamingConvention().Options;
        await using (var contexto = new InventarioDbContext(opciones))
            await contexto.Database.EnsureDeletedAsync();

        // Crear el cliente arranca la API, que aplica las migraciones sobre la base vacía.
        CreateClient().Dispose();
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;
}

[CollectionDefinition(Nombre)]
public sealed class ColeccionApi : ICollectionFixture<FabricaApi>
{
    public const string Nombre = "API";
}
