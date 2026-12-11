using System;

namespace Domain
{
    /// <summary>
    /// Interfaz "estrecha" del Memento: lo único que ve el caretaker.
    /// No expone la salud guardada; solo el Personaje que lo creó puede leerla.
    /// </summary>
    public interface IMementoPersonaje
    {
        DateTime Fecha { get; }
    }
}
