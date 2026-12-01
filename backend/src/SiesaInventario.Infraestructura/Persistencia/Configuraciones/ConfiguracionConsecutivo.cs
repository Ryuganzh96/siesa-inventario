using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Infraestructura.Persistencia.Configuraciones;

internal sealed class ConfiguracionConsecutivo : IEntityTypeConfiguration<Consecutivo>
{
    public void Configure(EntityTypeBuilder<Consecutivo> builder)
    {
        builder.ToTable("consecutivos");
        builder.HasKey(c => c.Tipo);
        builder.Property(c => c.Tipo).HasMaxLength(20);

        builder.HasData(
            new Consecutivo { Tipo = nameof(TipoDocumento.Compra), UltimoNumero = 0 },
            new Consecutivo { Tipo = nameof(TipoDocumento.Venta), UltimoNumero = 0 });
    }
}
