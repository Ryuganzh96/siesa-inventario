using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Infraestructura.Persistencia.Configuraciones;

internal sealed class ConfiguracionTercero : IEntityTypeConfiguration<Tercero>
{
    public void Configure(EntityTypeBuilder<Tercero> builder)
    {
        builder.ToTable("terceros", t =>
            t.HasCheckConstraint("ck_terceros_con_rol", "es_cliente OR es_proveedor"));

        builder.HasKey(t => t.Id);
        builder.HasIndex(t => t.Identificacion).IsUnique();

        builder.Property(t => t.Identificacion).HasMaxLength(Tercero.LongitudIdentificacion).IsRequired();
        builder.Property(t => t.Nombre).HasMaxLength(Tercero.LongitudNombre).IsRequired();
        builder.Property(t => t.Correo).HasMaxLength(Tercero.LongitudCorreo);
        builder.Property(t => t.Telefono).HasMaxLength(Tercero.LongitudTelefono);
    }
}
