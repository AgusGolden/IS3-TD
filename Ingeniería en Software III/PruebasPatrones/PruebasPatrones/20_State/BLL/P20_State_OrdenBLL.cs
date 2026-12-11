using System.Collections.Generic;
using PruebasPatrones.P20_State.Domain;

namespace PruebasPatrones.P20_State.BLL
{
    // Casos de uso sobre las órdenes. Busca la orden por número y le pide la operación;
    // la regla de "qué se puede hacer en cada estado" vive en los estados, no acá.
    public class P20_State_OrdenBLL
    {
        private readonly Dictionary<int, P20_State_OrdenReparacion> _ordenes = new Dictionary<int, P20_State_OrdenReparacion>();

        public P20_State_OrdenReparacion CrearOrden(int numero)
        {
            if (_ordenes.ContainsKey(numero))
                throw new System.InvalidOperationException($"Ya existe la orden #{numero}.");
            var orden = new P20_State_OrdenReparacion(numero);
            _ordenes.Add(numero, orden);
            return orden;
        }

        public string AvanzarEtapa(int numero) { return Obtener(numero).Avanzar(); }
        public string IntentarCancelar(int numero) { return Obtener(numero).Cancelar(); }
        public string EstadoDe(int numero) { return Obtener(numero).EstadoActual.Nombre; }

        private P20_State_OrdenReparacion Obtener(int numero)
        {
            P20_State_OrdenReparacion orden;
            if (!_ordenes.TryGetValue(numero, out orden))
                throw new KeyNotFoundException($"No existe la orden #{numero}.");
            return orden;
        }
    }
}
