using System;

namespace PruebasPatrones.P18_Memento.Domain
{
    // Originator: crea y restaura sus propios mementos
    public class P18_Memento_Personaje
    {
        public string Nombre { get; private set; }
        public int Velocidad { get; private set; }
        public int Salud { get; private set; }
    
        public P18_Memento_Personaje(string nombre, int velocidad)
        {
            Nombre = nombre;
            Velocidad = velocidad;
            Salud = 100;
        }
    
        public string RecibirGolpe(P18_Memento_TipoGolpe golpe)
        {
            Salud = Math.Max(0, Salud - (int)golpe);
            return $"[{Nombre}] Recibió golpe {golpe} (-{(int)golpe}). Salud actual: {Salud}";
        }
    
        public P18_Memento_PersonajeMemento GuardarEstado()
        {
            return new P18_Memento_PersonajeMemento(Salud);
        }
    
        public string RestaurarEstado(P18_Memento_PersonajeMemento memento)
        {
            if (memento == null) throw new System.ArgumentNullException(nameof(memento));
            Salud = memento.SaludGuardada;
            return $"[{Nombre}] ¡Salud recuperada! Salud restaurada a: {Salud}";
        }
    }
}
