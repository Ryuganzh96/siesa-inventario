using SiesaInventario.Dominio.Comun;
using SiesaInventario.Dominio.Terceros;

namespace SiesaInventario.Dominio.Pruebas.Terceros;

public class TerceroPruebas
{
    [Fact]
    public void Crear_SinRol_LanzaExcepcion()
    {
        Assert.Throws<ExcepcionDominio>(() => new Tercero("900123456", "Acme", null, null, false, false));
    }

    [Fact]
    public void Crear_ConCorreoInvalido_LanzaExcepcion()
    {
        Assert.Throws<ExcepcionDominio>(() => new Tercero("900123456", "Acme", "no-es-correo", null, true, false));
    }

    [Fact]
    public void Crear_PuedeSerClienteYProveedorALaVez()
    {
        var tercero = new Tercero(" 900123456 ", "Acme S.A.S.", "compras@acme.co", null, true, true);

        Assert.Equal("900123456", tercero.Identificacion);
        tercero.AsegurarEsCliente();
        tercero.AsegurarEsProveedor();
    }

    [Fact]
    public void AsegurarEsProveedor_TerceroSoloCliente_LanzaExcepcion()
    {
        var tercero = new Tercero("1020304050", "Ana Pérez", null, null, esCliente: true, esProveedor: false);

        Assert.Throws<ExcepcionDominio>(tercero.AsegurarEsProveedor);
    }
}
