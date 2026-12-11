using BE.Models;

namespace BLL.Flyweight;

// Fábrica responsable de crear y reutilizar instancias de Icono
public class IconoFactory
{
    // Diccionario interno que funciona como "pool" de objetos compartidos
    private readonly Dictionary<string, Icono> _pool = new();

    // Obtiene un Icono ya creado o, si no existe, lo crea y lo guarda en el pool
    public Icono Obtener(string nombre)
    {
        // Si ya existe en el pool ? lo devuelve
        // Si no existe ? lo crea y lo agrega al pool
        return _pool.TryGetValue(nombre, out var i)
            ? i
            : _pool[nombre] = new Icono { Nombre = nombre };
    }

    // Devuelve cuántos objetos únicos hay en el pool
    public int CantidadCompartidos => _pool.Count;
}
