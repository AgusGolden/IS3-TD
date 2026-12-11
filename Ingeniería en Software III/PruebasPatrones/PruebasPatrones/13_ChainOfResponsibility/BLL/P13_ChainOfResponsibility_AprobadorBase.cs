using PruebasPatrones.P13_ChainOfResponsibility.Domain;

namespace PruebasPatrones.P13_ChainOfResponsibility.BLL
{
    // Handler: define cómo se recorre la cadena. Las subclases solo dicen SI pueden aprobar.
    public abstract class P13_ChainOfResponsibility_AprobadorBase
    {
        private P13_ChainOfResponsibility_AprobadorBase _siguiente;

        protected abstract string Cargo { get; }
        protected abstract bool PuedeAprobar(P13_ChainOfResponsibility_Prestamo prestamo);

        // Devuelve el siguiente para poder encadenar: a.EstablecerSiguiente(b).EstablecerSiguiente(c)
        public P13_ChainOfResponsibility_AprobadorBase EstablecerSiguiente(P13_ChainOfResponsibility_AprobadorBase siguiente)
        {
            _siguiente = siguiente;
            return siguiente;
        }

        public string Procesar(P13_ChainOfResponsibility_Prestamo prestamo)
        {
            // 1. ¿Me corresponde? Lo resuelvo yo.
            if (PuedeAprobar(prestamo))
            {
                prestamo.Aprobado = true;
                prestamo.AprobadoPor = Cargo;
                return $"Préstamo de ${prestamo.MontoSolicitado:N0} para {prestamo.Cliente.Nombre} -> Aprobado por {Cargo}.";
            }

            // 2. No me corresponde: lo paso al siguiente eslabón.
            if (_siguiente != null)
                return _siguiente.Procesar(prestamo);

            // 3. Fin de la cadena sin responsable.
            return $"Préstamo de ${prestamo.MontoSolicitado:N0} para {prestamo.Cliente.Nombre} -> Nadie en la cadena puede aprobarlo.";
        }
    }
}
