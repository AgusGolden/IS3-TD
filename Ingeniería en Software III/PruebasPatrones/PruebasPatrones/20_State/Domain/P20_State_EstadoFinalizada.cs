using System;

namespace PruebasPatrones.P20_State.Domain
{
    public class P20_State_EstadoFinalizada : P20_State_IEstadoOrden
    {
        public string Nombre { get { return "Finalizada"; } }
    
        public string Avanzar(P20_State_OrdenReparacion orden)
        {
            return $"Orden #{orden.Numero}: ya está Finalizada, no hay más etapas.";
        }
    
        public string Cancelar(P20_State_OrdenReparacion orden)
        {
            return $"Orden #{orden.Numero}: NO se puede cancelar una orden ya Finalizada.";
        }
    }
}
