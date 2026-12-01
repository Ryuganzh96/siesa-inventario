using Microsoft.EntityFrameworkCore;
using SiesaInventario.Dominio.Compras;
using SiesaInventario.Dominio.Inventario;
using SiesaInventario.Dominio.Productos;
using SiesaInventario.Dominio.Terceros;
using SiesaInventario.Dominio.Ventas;

namespace SiesaInventario.Infraestructura.Persistencia;

public sealed class InventarioDbContext(DbContextOptions<InventarioDbContext> opciones) : DbContext(opciones)
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Tercero> Terceros => Set<Tercero>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<MovimientoInventario> Movimientos => Set<MovimientoInventario>();
    public DbSet<Consecutivo> Consecutivos => Set<Consecutivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventarioDbContext).Assembly);
}
