using System;

namespace PruebasPatrones.P11_Flyweight.Domain
{
    // Contexto: guarda solo el estado extrínseco (único de cada árbol)
    public class P11_Flyweight_Arbol
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public P11_Flyweight_TipoArbol Tipo { get; private set; }
    
        public P11_Flyweight_Arbol(int x, int y, P11_Flyweight_TipoArbol tipo)
        {
            X = x;
            Y = y;
            Tipo = tipo ?? throw new System.ArgumentNullException(nameof(tipo));
        }
    
        public string Dibujar()
        {
            return Tipo.Dibujar(X, Y);
        }
    }
}
