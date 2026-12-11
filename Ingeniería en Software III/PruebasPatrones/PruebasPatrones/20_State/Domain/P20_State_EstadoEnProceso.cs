using System;

namespace PruebasPatrones.P20_State.Domain
{
    public class P20_State_EstadoEnProceso : P20_State_IEstadoOrden
    {
        public string Nombre { get { return "En Proceso"; } }
    
        public string Avanzar(P20_State_OrdenReparacion orden)
        {
            orden.CambiarEstado(new P20_State_EstadoFinalizada());
            return $"Orden #{orden.Numero}: pasa de En Proceso -> Finalizada.";
        }
    
        public string Cancelar(P20_State_OrdenReparacion orden)
        {
            return $"Orden #{orden.Numero}: NO se puede cancelar mientras está En Proceso.";
        }
    }
}
