using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Infraestructura.Persistencia.Configuraciones;

/// <summary>Configuración común de las líneas de compra y de venta.</summary>
internal abstract class ConfiguracionLinea<TLinea> : IEntityTypeConfiguration<TLinea> where TLinea : LineaDocumento
{
    protected abstract string Tabla { get; }

    public void Configure(EntityTypeBuilder<TLinea> builder)
    {
        builder.ToTable(Tabla, t => t.HasCheckConstraint($"ck_{Tabla}_cantidad_positiva", "cantidad > 0"));
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Cantidad).HasPrecision(Precision.Digitos, Precision.DecimalesCantidad);

        builder.HasOne(l => l.Producto).WithMany()
            .HasForeignKey(l => l.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        ConfigurarValores(builder);
    }

    protected abstract void ConfigurarValores(EntityTypeBuilder<TLinea> builder);
}
