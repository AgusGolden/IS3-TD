using System;

namespace PruebasPatrones.P20_State.Domain
{
    public class P20_State_EstadoCancelada : P20_State_IEstadoOrden
    {
        public string Nombre { get { return "Cancelada"; } }
        public string Avanzar(P20_State_OrdenReparacion orden) { return $"Orden #{orden.Numero}: una orden cancelada no puede avanzar."; }
        public string Cancelar(P20_State_OrdenReparacion orden) { return $"Orden #{orden.Numero}: ya está Cancelada."; }
    }
}
