using BE.Models;

namespace BE.Models;

// Representa un objeto que utiliza un Icono compartido (Flyweight)
public class Marcador
{
    // Referencia al objeto compartido (no se duplica la imagen en memoria)
    public Icono IconoCompartido { get; set; } = new Icono();

    // Posición en un plano (coordenadas)
    public int X { get; set; }
    public int Y { get; set; }

    // Texto descriptivo (ej: "M0", "M1", ...)
    public string Etiqueta { get; set; } = "";
}
