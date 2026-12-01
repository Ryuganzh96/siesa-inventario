using System.Net.Mail;
using SiesaInventario.Dominio.Comun;

namespace SiesaInventario.Dominio.Terceros;

/// <summary>
/// Persona o empresa con la que se negocia. Un mismo tercero puede ser cliente y proveedor.
/// </summary>
public sealed class Tercero : EntidadBase
{
    public const int LongitudIdentificacion = 20;
    public const int LongitudNombre = 150;
    public const int LongitudCorreo = 150;
    public const int LongitudTelefono = 30;

    public string Identificacion { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string? Correo { get; private set; }
    public string? Telefono { get; private set; }
    public bool EsCliente { get; private set; }
    public bool EsProveedor { get; private set; }

    private Tercero() { }

    public Tercero(string identificacion, string nombre, string? correo, string? telefono, bool esCliente, bool esProveedor)
    {
        Identificacion = NormalizarIdentificacion(identificacion);
        Actualizar(nombre, correo, telefono, esCliente, esProveedor);
    }

    public static string NormalizarIdentificacion(string? identificacion) =>
        Guardas.TextoObligatorio(identificacion, "identificación", LongitudIdentificacion);

    public void Actualizar(string nombre, string? correo, string? telefono, bool esCliente, bool esProveedor)
    {
        if (!esCliente && !esProveedor)
            throw new ExcepcionDominio("El tercero debe ser cliente, proveedor o ambos.");

        Nombre = Guardas.TextoObligatorio(nombre, "nombre", LongitudNombre);
        Correo = ValidarCorreo(Guardas.TextoOpcional(correo, "correo", LongitudCorreo));
        Telefono = Guardas.TextoOpcional(telefono, "teléfono", LongitudTelefono);
        EsCliente = esCliente;
        EsProveedor = esProveedor;
    }

    public void AsegurarEsProveedor()
    {
        if (!EsProveedor)
            throw new ExcepcionDominio($"El tercero {Nombre} no está registrado como proveedor.");
    }

    public void AsegurarEsCliente()
    {
        if (!EsCliente)
            throw new ExcepcionDominio($"El tercero {Nombre} no está registrado como cliente.");
    }

    private static string? ValidarCorreo(string? correo)
    {
        if (correo is not null && !MailAddress.TryCreate(correo, out _))
            throw new ExcepcionDominio($"El correo '{correo}' no tiene un formato válido.");
        return correo;
    }
}
