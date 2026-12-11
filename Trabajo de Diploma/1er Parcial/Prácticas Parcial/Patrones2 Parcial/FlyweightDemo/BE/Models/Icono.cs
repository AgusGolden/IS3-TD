namespace BE.Models;

// Representa el objeto pesado que se quiere compartir
public class Icono
{
    // Nombre del icono (ej: "Rojo", "Azul", "Verde")
    public string Nombre { get; set; } = "";

    // Array de bytes que simula los datos binarios de la imagen del icono
    // Se inicializa con 1 KB para simular que es un objeto costoso en memoria
    public byte[] Pixels { get; set; } = new byte[1024];
}
