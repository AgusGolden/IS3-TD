using System;

namespace PruebasPatrones.P20_State.Domain
{
    public class P20_State_EstadoPendiente : P20_State_IEstadoOrden
    {
        public string Nombre { get { return "Pendiente"; } }
    
        public string Avanzar(P20_State_OrdenReparacion orden)
        {
            orden.CambiarEstado(new P20_State_EstadoEnProceso());
            return $"Orden #{orden.Numero}: pasa de Pendiente -> En Proceso.";
        }
    
        public string Cancelar(P20_State_OrdenReparacion orden)
        {
            orden.CambiarEstado(new P20_State_EstadoCancelada());
            return $"Orden #{orden.Numero}: cancelada estando Pendiente.";
        }
    }
}
