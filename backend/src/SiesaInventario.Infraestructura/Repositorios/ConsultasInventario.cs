using Microsoft.EntityFrameworkCore;
using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Aplicacion.Inventario;
using SiesaInventario.Aplicacion.Productos;
using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Documentos;
using SiesaInventario.Dominio.Inventario;
using SiesaInventario.Infraestructura.Persistencia;

namespace SiesaInventario.Infraestructura.Repositorios;

internal sealed class ConsultasInventario(InventarioDbContext contexto) : IConsultasInventario
{
    public async Task<IReadOnlyList<MovimientoKardexRespuesta>> KardexAsync(int productoId, CancellationToken ct)
    {
        var filas = await (
                from m in contexto.Movimientos.AsNoTracking()
                where m.ProductoId == productoId
                join c in contexto.Compras on m.CompraId equals c.Id into compras
                from c in compras.DefaultIfEmpty()
                join v in contexto.Ventas on m.VentaId equals v.Id into ventas
                from v in ventas.DefaultIfEmpty()
                orderby m.Id
                select new { Movimiento = m, NumeroCompra = c != null ? c.Numero : null, NumeroVenta = v != null ? v.Numero : null })
            .ToListAsync(ct);

        return filas.Select(f =>
        {
            var m = f.Movimiento;
            var esEntrada = m.Tipo.EsEntrada();
            return new MovimientoKardexRespuesta(
                m.Id, m.Fecha, m.Tipo, f.NumeroCompra ?? f.NumeroVenta ?? string.Empty, m.CompraId, m.VentaId,
                esEntrada ? m.Cantidad : 0, esEntrada ? 0 : m.Cantidad,
                m.CostoUnitario, m.SaldoCantidad, m.CostoPromedioResultante);
        }).ToList();
    }

    public async Task<ResumenInventarioRespuesta> ResumenAsync(CancellationToken ct)
    {
        var productos = contexto.Productos.AsNoTracking();

        var activos = await productos.CountAsync(p => p.Activo, ct);
        var valor = await productos.SumAsync(p => p.Existencia * p.CostoPromedio, ct);
        var bajoStock = await productos
            .Where(p => p.Activo && p.Existencia < p.StockMinimo)
            .OrderBy(p => p.Codigo)
            .ToListAsync(ct);

        var compras = await contexto.Compras.CountAsync(c => c.Estado == EstadoDocumento.Confirmado, ct);
        var ventasConfirmadas = contexto.Ventas.Where(v => v.Estado == EstadoDocumento.Confirmado);
        var cantidadVentas = await ventasConfirmadas.CountAsync(ct);
        var totalVentas = await ventasConfirmadas.SumAsync(v => v.Total, ct);

        return new ResumenInventarioRespuesta(activos, Redondeo.Valor(valor), compras, cantidadVentas, totalVentas,
            bajoStock.Select(ProductoRespuesta.Desde).ToList());
    }
}
