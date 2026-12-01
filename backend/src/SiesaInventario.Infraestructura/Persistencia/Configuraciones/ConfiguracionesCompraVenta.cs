using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiesaInventario.Dominio.Compras;
using SiesaInventario.Dominio.Ventas;

namespace SiesaInventario.Infraestructura.Persistencia.Configuraciones;

internal sealed class ConfiguracionCompra : ConfiguracionDocumento<Compra, LineaCompra>
{
    protected override string Tabla => "compras";
    protected override string ColumnaTercero => "proveedor_id";
}

internal sealed class ConfiguracionVenta : ConfiguracionDocumento<Venta, LineaVenta>
{
    protected override string Tabla => "ventas";
    protected override string ColumnaTercero => "cliente_id";
}

internal sealed class ConfiguracionLineaCompra : ConfiguracionLinea<LineaCompra>
{
    protected override string Tabla => "lineas_compra";

    protected override void ConfigurarValores(EntityTypeBuilder<LineaCompra> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint("ck_lineas_compra_costo_no_negativo", "costo_unitario >= 0"));
        builder.Property(l => l.CostoUnitario).HasPrecision(Precision.Digitos, Precision.DecimalesCosto);
    }
}

internal sealed class ConfiguracionLineaVenta : ConfiguracionLinea<LineaVenta>
{
    protected override string Tabla => "lineas_venta";

    protected override void ConfigurarValores(EntityTypeBuilder<LineaVenta> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint("ck_lineas_venta_precio_no_negativo", "precio_unitario >= 0"));
        builder.Property(l => l.PrecioUnitario).HasPrecision(Precision.Digitos, Precision.DecimalesValor);
        builder.Property(l => l.CostoUnitario).HasPrecision(Precision.Digitos, Precision.DecimalesCosto);
    }
}
