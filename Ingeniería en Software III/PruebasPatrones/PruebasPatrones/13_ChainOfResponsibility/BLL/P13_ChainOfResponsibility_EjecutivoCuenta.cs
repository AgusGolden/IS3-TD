using PruebasPatrones.P13_ChainOfResponsibility.Domain;

namespace PruebasPatrones.P13_ChainOfResponsibility.BLL
{
    // ConcreteHandler: aprueba hasta $100.000
    public class P13_ChainOfResponsibility_EjecutivoCuenta : P13_ChainOfResponsibility_AprobadorBase
    {
        protected override string Cargo { get { return "Ejecutivo de Cuenta"; } }

        protected override bool PuedeAprobar(P13_ChainOfResponsibility_Prestamo prestamo)
        {
            return prestamo.MontoSolicitado <= 100000m;
        }
    }
}
