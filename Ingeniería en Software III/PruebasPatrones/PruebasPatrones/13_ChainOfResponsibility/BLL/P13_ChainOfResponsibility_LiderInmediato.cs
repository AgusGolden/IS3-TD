using PruebasPatrones.P13_ChainOfResponsibility.Domain;

namespace PruebasPatrones.P13_ChainOfResponsibility.BLL
{
    // ConcreteHandler: aprueba hasta $500.000
    public class P13_ChainOfResponsibility_LiderInmediato : P13_ChainOfResponsibility_AprobadorBase
    {
        protected override string Cargo { get { return "Líder Inmediato"; } }

        protected override bool PuedeAprobar(P13_ChainOfResponsibility_Prestamo prestamo)
        {
            return prestamo.MontoSolicitado <= 500000m;
        }
    }
}
