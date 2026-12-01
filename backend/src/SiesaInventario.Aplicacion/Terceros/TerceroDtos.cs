using System.ComponentModel.DataAnnotations;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Aplicacion.Terceros;

public enum RolTercero
{
    Cliente = 1,
    Proveedor = 2
}

public sealed record GuardarTerceroSolicitud(
    [Required] string Identificacion,
    [Required] string Nombre,
    string? Correo,
    string? Telefono,
    bool EsCliente,
    bool EsProveedor);

public sealed record TerceroRespuesta(
    int Id,
    string Identificacion,
    string Nombre,
    string? Correo,
    string? Telefono,
    bool EsCliente,
    bool EsProveedor)
{
    public static TerceroRespuesta Desde(Tercero t) =>
        new(t.Id, t.Identificacion, t.Nombre, t.Correo, t.Telefono, t.EsCliente, t.EsProveedor);
}
