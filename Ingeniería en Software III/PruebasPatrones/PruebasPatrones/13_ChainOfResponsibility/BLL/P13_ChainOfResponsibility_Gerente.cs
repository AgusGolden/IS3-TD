using PruebasPatrones.P13_ChainOfResponsibility.Domain;

namespace PruebasPatrones.P13_ChainOfResponsibility.BLL
{
    // ConcreteHandler: aprueba hasta $1.000.000
    public class P13_ChainOfResponsibility_Gerente : P13_ChainOfResponsibility_AprobadorBase
    {
        protected override string Cargo { get { return "Gerente"; } }

        protected override bool PuedeAprobar(P13_ChainOfResponsibility_Prestamo prestamo)
        {
            return prestamo.MontoSolicitado <= 1000000m;
        }
    }
}
