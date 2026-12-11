using System;
using Domain;

namespace BLL.Aprobadores
{
    /// <summary>
    /// Handler de la cadena. Cada eslabón decide si puede aprobar el préstamo;
    /// si no puede, lo pasa al siguiente. Quien pide la aprobación no sabe
    /// quién la termina dando.
    /// </summary>
    public abstract class AprobadorPrestamo
    {
        private AprobadorPrestamo _siguiente;

        /// <summary>Cargo que queda registrado en el préstamo cuando este eslabón lo aprueba.</summary>
        public abstract string Cargo { get; }

        /// <summary>
        /// Encadena el siguiente eslabón y lo devuelve, para armar la cadena en una línea:
        /// a.EstablecerSiguiente(b).EstablecerSiguiente(c)...
        /// </summary>
        public AprobadorPrestamo EstablecerSiguiente(AprobadorPrestamo siguiente)
        {
            _siguiente = siguiente ?? throw new ArgumentNullException(nameof(siguiente));
            return siguiente;
        }

        public void Procesar(Prestamo prestamo)
        {
            if (prestamo == null)
                throw new ArgumentNullException(nameof(prestamo));

            if (PuedeAprobar(prestamo))
            {
                prestamo.Aprobar(Cargo);
                return;
            }

            if (_siguiente == null)
                throw new InvalidOperationException($"Ningún eslabón de la cadena puede aprobar un préstamo de {prestamo.Monto:N2}.");

            _siguiente.Procesar(prestamo);
        }

        protected abstract bool PuedeAprobar(Prestamo prestamo);
    }
}
