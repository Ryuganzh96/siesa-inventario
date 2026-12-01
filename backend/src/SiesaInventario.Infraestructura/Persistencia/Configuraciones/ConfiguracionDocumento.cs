using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Infraestructura.Persistencia.Configuraciones;

/// <summary>
/// Configuración común de compras y ventas: encabezado, líneas y relación con el kardex.
/// Cada documento tiene sus propias tablas porque las líneas guardan datos distintos.
/// </summary>
internal abstract class ConfiguracionDocumento<TDocumento, TLinea> : IEntityTypeConfiguration<TDocumento>
    where TDocumento : DocumentoInventario<TLinea>
    where TLinea : LineaDocumento
{
    protected abstract string Tabla { get; }
    protected abstract string ColumnaTercero { get; }

    public void Configure(EntityTypeBuilder<TDocumento> builder)
    {
        builder.ToTable(Tabla, t => t.HasCheckConstraint($"ck_{Tabla}_total_no_negativo", "total >= 0"));
        builder.HasKey(d => d.Id);
        builder.HasIndex(d => d.Numero).IsUnique();
        builder.HasIndex(d => d.Estado);

        builder.Property(d => d.Numero).HasMaxLength(20);
        builder.Property(d => d.Estado).HasConversion<string>().HasMaxLength(15);
        builder.Property(d => d.Observaciones).HasMaxLength(DocumentoInventario<TLinea>.LongitudObservaciones);
        builder.Property(d => d.Total).HasPrecision(Precision.Digitos, Precision.DecimalesValor);
        builder.Property(d => d.TerceroId).HasColumnName(ColumnaTercero);

        builder.HasOne(d => d.Tercero).WithMany()
            .HasForeignKey(d => d.TerceroId)
            .OnDelete(DeleteBehavior.Restrict);

        // Las líneas pertenecen al documento: si se elimina un borrador, se eliminan sus líneas.
        builder.HasMany(d => d.Lineas).WithOne()
            .HasForeignKey(ClaveForanea)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(d => d.Lineas).UsePropertyAccessMode(PropertyAccessMode.Field);

        // El kardex nunca se borra en cascada: un documento con movimientos no puede eliminarse.
        builder.HasMany(d => d.Movimientos).WithOne()
            .HasForeignKey(ClaveForanea)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(d => d.Movimientos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    /// <summary>Nombre de la propiedad FK hacia el documento ("CompraId", "VentaId").</summary>
    private static string ClaveForanea => $"{typeof(TDocumento).Name}Id";
}
