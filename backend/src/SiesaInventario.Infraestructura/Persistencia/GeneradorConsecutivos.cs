using Microsoft.EntityFrameworkCore;
using SiesaInventario.Aplicacion.Abstracciones;
using SiesaInventario.Dominio.Documentos;

namespace SiesaInventario.Infraestructura.Persistencia;

/// <summary>
/// Incrementa el consecutivo con un UPDATE … RETURNING: la fila queda bloqueada hasta el fin de
/// la transacción, así dos confirmaciones simultáneas nunca reciben el mismo número y un rollback
/// devuelve el número (sin huecos).
/// </summary>
internal sealed class GeneradorConsecutivos(InventarioDbContext contexto) : IGeneradorConsecutivos
{
    private static readonly Dictionary<TipoDocumento, string> Prefijos = new()
    {
        [TipoDocumento.Compra] = "CO",
        [TipoDocumento.Venta] = "VE"
    };

    public async Task<string> SiguienteAsync(TipoDocumento tipo, CancellationToken ct)
    {
        var clave = tipo.ToString();
        var numeros = await contexto.Database
            .SqlQuery<int>($"UPDATE consecutivos SET ultimo_numero = ultimo_numero + 1 WHERE tipo = {clave} RETURNING ultimo_numero AS \"Value\"")
            .ToListAsync(ct);

        if (numeros.Count != 1)
            throw new InvalidOperationException($"No está configurado el consecutivo para {clave}.");

        return $"{Prefijos[tipo]}-{numeros[0]:D6}";
    }
}
