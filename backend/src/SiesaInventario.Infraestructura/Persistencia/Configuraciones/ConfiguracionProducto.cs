using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Infraestructura.Persistencia.Configuraciones;

internal sealed class ConfiguracionProducto : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("productos", t =>
        {
            // Última línea de defensa: aunque hubiera un error en el código, la base de datos
            // nunca acepta existencias negativas.
            t.HasCheckConstraint("ck_productos_existencia_no_negativa", "existencia >= 0");
            t.HasCheckConstraint("ck_productos_costo_no_negativo", "costo_promedio >= 0");
            t.HasCheckConstraint("ck_productos_precio_no_negativo", "precio_venta >= 0");
        });

        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.Codigo).IsUnique();

        builder.Property(p => p.Codigo).HasMaxLength(Producto.LongitudCodigo).IsRequired();
        builder.Property(p => p.Nombre).HasMaxLength(Producto.LongitudNombre).IsRequired();
        builder.Property(p => p.UnidadMedida).HasMaxLength(Producto.LongitudUnidadMedida).IsRequired();
        builder.Property(p => p.PrecioVenta).HasPrecision(Precision.Digitos, Precision.DecimalesValor);
        builder.Property(p => p.StockMinimo).HasPrecision(Precision.Digitos, Precision.DecimalesCantidad);
        builder.Property(p => p.Existencia).HasPrecision(Precision.Digitos, Precision.DecimalesCantidad);
        builder.Property(p => p.CostoPromedio).HasPrecision(Precision.Digitos, Precision.DecimalesCosto);
    }
}
