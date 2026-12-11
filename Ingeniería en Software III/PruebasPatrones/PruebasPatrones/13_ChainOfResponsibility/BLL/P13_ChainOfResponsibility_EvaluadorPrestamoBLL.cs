using System;
using PruebasPatrones.P13_ChainOfResponsibility.Domain;

namespace PruebasPatrones.P13_ChainOfResponsibility.BLL
{
    public class P13_ChainOfResponsibility_EvaluadorPrestamoBLL
    {
        private readonly P13_ChainOfResponsibility_AprobadorBase _cadena;
    
        public P13_ChainOfResponsibility_EvaluadorPrestamoBLL()
        {
            var ejecutivo = new P13_ChainOfResponsibility_EjecutivoCuenta();
            var lider = new P13_ChainOfResponsibility_LiderInmediato();
            var gerente = new P13_ChainOfResponsibility_Gerente();
            var director = new P13_ChainOfResponsibility_Director();
    
            // Se arma la cadena en orden: Ejecutivo -> Líder -> Gerente -> Director
            ejecutivo.EstablecerSiguiente(lider)
                     .EstablecerSiguiente(gerente)
                     .EstablecerSiguiente(director);
    
            _cadena = ejecutivo;
        }
    
        public string Evaluar(P13_ChainOfResponsibility_Prestamo prestamo)
        {
            if (prestamo == null) throw new System.ArgumentNullException(nameof(prestamo));
            if (prestamo.Cliente == null) throw new System.ArgumentException("El préstamo debe tener un cliente.", nameof(prestamo));
            if (prestamo.MontoSolicitado <= 0) throw new System.ArgumentOutOfRangeException(nameof(prestamo), "El monto debe ser positivo.");
            return _cadena.Procesar(prestamo);
        }
    }
}
