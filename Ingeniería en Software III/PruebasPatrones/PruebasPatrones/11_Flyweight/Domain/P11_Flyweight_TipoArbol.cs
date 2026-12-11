using System;

namespace PruebasPatrones.P11_Flyweight.Domain
{
    // Flyweight: estado intrínseco (pesado e inmutable, compartido entre miles de árboles)
    public class P11_Flyweight_TipoArbol
    {
        public string Especie { get; private set; }
        public string Color { get; private set; }
        public string Textura { get; private set; }
    
        public P11_Flyweight_TipoArbol(string especie, string color, string textura)
        {
            Especie = especie;
            Color = color;
            Textura = textura;
        }
    
        public string Dibujar(int x, int y)
        {
            return $"Dibujando {Especie} ({Color}) en ({x}, {y})";
        }
    }
}
