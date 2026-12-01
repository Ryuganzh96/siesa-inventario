using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Productos;

namespace SiesaInventario.Dominio.Pruebas;

/// <summary>Utilidades para construir objetos de dominio en las pruebas.</summary>
internal static class Fabrica
{
    public static readonly DateTime Fecha = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    public static Producto Producto(int id, string codigo = "P-001", decimal existencia = 0, decimal costo = 0)
    {
        var producto = new Producto(codigo, $"Producto {codigo}", "UND", 1_000m, 0m);
        AsignarId(producto, id);
        if (existencia > 0)
            producto.RegistrarEntrada(existencia, costo);
        return producto;
    }

    public static Dictionary<int, Producto> Diccionario(params Producto[] productos) =>
        productos.ToDictionary(p => p.Id);

    /// <summary>Simula la identidad asignada por la base de datos.</summary>
    public static void AsignarId(EntidadBase entidad, int id) =>
        typeof(EntidadBase).GetProperty(nameof(EntidadBase.Id))!.SetValue(entidad, id);
}
