namespace PruebasPatrones.P18_Memento.Domain
{
    // Memento: instantánea del estado del personaje.
    // Es "opaco" para el resto del sistema: constructor y datos son internal, así que solo
    // el Originator (Personaje, que está en el mismo ensamblado Domain) puede crearlo y leerlo.
    // El Caretaker (en BLL) solo puede guardarlo y devolverlo.
    public sealed class P18_Memento_PersonajeMemento
    {
        internal int SaludGuardada { get; private set; }
        public System.DateTime FechaGuardado { get; private set; }   // dato no sensible, visible para mostrar

        internal P18_Memento_PersonajeMemento(int salud)
        {
            SaludGuardada = salud;
            FechaGuardado = System.DateTime.Now;
        }
    }
}
