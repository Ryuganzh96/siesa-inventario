using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SiesaInventario.Dominio.Productos;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Infraestructura.Persistencia;

/// <summary>Aplica las migraciones pendientes y, opcionalmente, carga datos de ejemplo.</summary>
public static class InicializadorBaseDatos
{
    public static async Task InicializarAsync(IServiceProvider proveedor, bool sembrarDatosDeEjemplo, CancellationToken ct = default)
    {
        await using var alcance = proveedor.CreateAsyncScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<InventarioDbContext>();

        await contexto.Database.MigrateAsync(ct);

        if (sembrarDatosDeEjemplo)
            await SembrarAsync(contexto, ct);
    }

    /// <summary>Catálogos de ejemplo (sin movimientos) para poder probar desde el navegador.</summary>
    private static async Task SembrarAsync(InventarioDbContext contexto, CancellationToken ct)
    {
        if (await contexto.Productos.AnyAsync(ct) || await contexto.Terceros.AnyAsync(ct))
            return;

        contexto.Productos.AddRange(
            new Producto("TOR-001", "Tornillo drywall 6x1\"", "UND", 150m, 500m),
            new Producto("CEM-050", "Cemento gris 50 kg", "BLT", 32_000m, 20m),
            new Producto("PIN-BLA", "Pintura blanca galón", "GAL", 68_000m, 10m),
            new Producto("CAB-12", "Cable eléctrico calibre 12", "MT", 2_800m, 200m),
            new Producto("TUB-PVC", "Tubo PVC 1/2\" x 6 m", "UND", 9_500m, 30m));

        contexto.Terceros.AddRange(
            new Tercero("900123456-1", "Distribuidora Ferretera del Valle S.A.S.", "compras@ferrevalle.co", "602 555 0101", esCliente: false, esProveedor: true),
            new Tercero("800987654-3", "Cementos y Agregados de Colombia S.A.", "ventas@cemagre.co", "601 555 0202", esCliente: false, esProveedor: true),
            new Tercero("1144556677", "Constructora Los Andes", "obras@losandes.co", "315 555 0303", esCliente: true, esProveedor: false),
            new Tercero("901222333-4", "Ferretería El Tornillo Feliz", "gerencia@tornillofeliz.co", "320 555 0404", esCliente: true, esProveedor: true));

        await contexto.SaveChangesAsync(ct);
    }
}
