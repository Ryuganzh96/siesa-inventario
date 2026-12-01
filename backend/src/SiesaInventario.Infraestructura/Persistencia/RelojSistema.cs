using SiesaInventario.Aplicacion.Abstracciones;

namespace SiesaInventario.Infraestructura.Persistencia;

internal sealed class RelojSistema : IReloj
{
    public DateTime Ahora => DateTime.UtcNow;
}
