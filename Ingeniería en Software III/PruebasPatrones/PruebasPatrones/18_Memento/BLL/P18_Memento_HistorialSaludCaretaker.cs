using System.Collections.Generic;
using PruebasPatrones.P18_Memento.Domain;

namespace PruebasPatrones.P18_Memento.BLL
{
    // Caretaker: administra el historial de checkpoints (soporta múltiples recuperaciones con Stack)
    public class P18_Memento_HistorialSaludCaretaker
    {
        private readonly Stack<P18_Memento_PersonajeMemento> _checkpoints = new Stack<P18_Memento_PersonajeMemento>();
    
        public void GuardarCheckpoint(P18_Memento_Personaje personaje)
        {
            if (personaje == null) throw new System.ArgumentNullException(nameof(personaje));
            _checkpoints.Push(personaje.GuardarEstado());
        }
    
        public string RecuperarUltimoCheckpoint(P18_Memento_Personaje personaje)
        {
            if (personaje == null) throw new System.ArgumentNullException(nameof(personaje));
            if (_checkpoints.Count == 0) return "No hay checkpoints guardados.";
            return personaje.RestaurarEstado(_checkpoints.Pop());
        }
    }
}
