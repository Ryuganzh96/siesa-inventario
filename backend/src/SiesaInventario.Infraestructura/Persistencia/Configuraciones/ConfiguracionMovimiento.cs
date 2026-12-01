using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiesaInventario.Dominio.Inventario;

namespace SiesaInventario.Infraestructura.Persistencia.Configuraciones;

internal sealed class ConfiguracionMovimiento : IEntityTypeConfiguration<MovimientoInventario>
{
    public void Configure(EntityTypeBuilder<MovimientoInventario> builder)
    {
        builder.ToTable("movimientos_inventario", t =>
        {
            t.HasCheckConstraint("ck_movimientos_un_documento", "(compra_id IS NULL) <> (venta_id IS NULL)");
            t.HasCheckConstraint("ck_movimientos_cantidad_positiva", "cantidad > 0");
            t.HasCheckConstraint("ck_movimientos_saldo_no_negativo", "saldo_cantidad >= 0");
        });

        builder.HasKey(m => m.Id);
        builder.HasIndex(m => new { m.ProductoId, m.Id }); // consulta del kardex en orden

        builder.Property(m => m.Tipo).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.Cantidad).HasPrecision(Precision.Digitos, Precision.DecimalesCantidad);
        builder.Property(m => m.CostoUnitario).HasPrecision(Precision.Digitos, Precision.DecimalesCosto);
        builder.Property(m => m.SaldoCantidad).HasPrecision(Precision.Digitos, Precision.DecimalesCantidad);
        builder.Property(m => m.CostoPromedioResultante).HasPrecision(Precision.Digitos, Precision.DecimalesCosto);

        builder.HasOne(m => m.Producto).WithMany()
            .HasForeignKey(m => m.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
