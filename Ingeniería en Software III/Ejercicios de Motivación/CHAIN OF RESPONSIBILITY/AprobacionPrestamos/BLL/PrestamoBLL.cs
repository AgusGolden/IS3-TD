using System;
using BLL.Aprobadores;
using Domain;

namespace BLL
{
    /// <summary>
    /// Servicio de negocio que usa la UI. Arma la cadena una sola vez y
    /// le entrega cada préstamo al primer eslabón.
    /// </summary>
    public class PrestamoBLL
    {
        private readonly AprobadorPrestamo _cadena;

        public PrestamoBLL() : this(CrearCadenaPorDefecto())
        {
        }

        /// <summary>Permite inyectar otra cadena (por ejemplo, con otros topes) sin tocar esta clase.</summary>
        public PrestamoBLL(AprobadorPrestamo cadena)
        {
            _cadena = cadena ?? throw new ArgumentNullException(nameof(cadena));
        }

        public Prestamo Solicitar(Cliente cliente, decimal monto)
        {
            var prestamo = new Prestamo(cliente, monto);
            _cadena.Procesar(prestamo);
            return prestamo;
        }

        private static AprobadorPrestamo CrearCadenaPorDefecto()
        {
            var primero = new EjecutivoCuenta();
            primero.EstablecerSiguiente(new LiderInmediato())
                   .EstablecerSiguiente(new Gerente())
                   .EstablecerSiguiente(new Director());
            return primero;
        }
    }
}
