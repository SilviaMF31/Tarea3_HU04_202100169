using PideYa.Models;

namespace PideYa.Services;

public sealed class CatalogoProductos
{
    private readonly object _sync = new();
    private readonly List<Producto> _productos =
    [
        new(1, "Hamburguesa", 28.00m, true),
        new(2, "Ensalada", 18.00m, true),
        new(3, "Jugo natural", 10.00m, true),
        new(4, "Sándwich de pollo", 20.00m, false)
    ];

    public IReadOnlyList<Producto> ObtenerTodos()
    {
        lock (_sync)
        {
            return _productos.ToArray();
        }
    }

    public IReadOnlyList<Producto> ObtenerActivos()
    {
        lock (_sync)
        {
            return _productos.Where(producto => producto.Activo).ToArray();
        }
    }

    public bool CambiarEstado(int id)
    {
        lock (_sync)
        {
            var indice = _productos.FindIndex(producto => producto.Id == id);
            if (indice < 0)
            {
                return false;
            }

            var producto = _productos[indice];
            _productos[indice] = producto with { Activo = !producto.Activo };
            return true;
        }
    }
}
