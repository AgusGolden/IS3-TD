using BE.Models;
// Importa la fábrica de iconos compartidos (patrón Flyweight)
using BLL.Flyweight;

// Punto de entrada principal
Console.WriteLine("=== Flyweight Demo ===");

// Crea la fábrica que gestionará los objetos compartidos (Iconos)
var f = new IconoFactory();

// Lista donde se guardarán los marcadores creados
var list = new List<Marcador>();

// Crea 1000 marcadores
for (int i = 0; i < 1000; i++)
{
    // Obtiene un icono compartido en base al color:
    // - Si el índice es múltiplo de 3 → "Rojo"
    // - Si el resto es 1 → "Azul"
    // - Si el resto es 2 → "Verde"
    var icon = f.Obtener(i % 3 == 0 ? "Rojo" : i % 3 == 1 ? "Azul" : "Verde");

    // Crea un marcador con:
    //   - Referencia al icono compartido
    //   - Coordenadas X, Y
    //   - Una etiqueta textual "M<i>"
    list.Add(new Marcador
    {
        IconoCompartido = icon,
        X = i,
        Y = i * 2,
        Etiqueta = $"M{i}"
    });
}

// Muestra cuántos iconos únicos se guardaron en memoria (deberían ser 3)
Console.WriteLine($"Iconos únicos: {f.CantidadCompartidos}");

// Muestra cuántos marcadores se generaron (deberían ser 1000)
Console.WriteLine($"Marcadores: {list.Count}");
