namespace PruebasPatrones.P20_State.Domain
{
    // Context: delega cada operación en su estado actual
    public class P20_State_OrdenReparacion
    {
        public int Numero { get; private set; }
        public P20_State_IEstadoOrden EstadoActual { get; private set; }

        public P20_State_OrdenReparacion(int numero)
        {
            if (numero <= 0) throw new System.ArgumentOutOfRangeException(nameof(numero), "El número debe ser positivo.");
            Numero = numero;
            EstadoActual = new P20_State_EstadoPendiente();   // estado inicial
        }

        // No hay ningún if/switch por estado: el objeto estado decide qué pasa
        public string Avanzar()
        {
            return EstadoActual.Avanzar(this);
        }

        public string Cancelar()
        {
            return EstadoActual.Cancelar(this);
        }

        // internal: solo las clases de estado (mismo ensamblado) pueden cambiar el estado
        internal void CambiarEstado(P20_State_IEstadoOrden nuevoEstado)
        {
            EstadoActual = nuevoEstado ?? throw new System.ArgumentNullException(nameof(nuevoEstado));
        }
    }
}
