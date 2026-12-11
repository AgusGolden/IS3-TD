using System;

namespace PruebasPatrones.P20_State.Domain
{
    public interface P20_State_IEstadoOrden
    {
        string Nombre { get; }
        string Avanzar(P20_State_OrdenReparacion orden);
        string Cancelar(P20_State_OrdenReparacion orden);
    }
}
