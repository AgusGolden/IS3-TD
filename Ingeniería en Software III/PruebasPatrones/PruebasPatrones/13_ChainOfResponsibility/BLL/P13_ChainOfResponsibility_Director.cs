using PruebasPatrones.P13_ChainOfResponsibility.Domain;

namespace PruebasPatrones.P13_ChainOfResponsibility.BLL
{
    // ConcreteHandler: último eslabón, aprueba cualquier monto mayor
    public class P13_ChainOfResponsibility_Director : P13_ChainOfResponsibility_AprobadorBase
    {
        protected override string Cargo { get { return "Director"; } }

        protected override bool PuedeAprobar(P13_ChainOfResponsibility_Prestamo prestamo)
        {
            return true;
        }
    }
}
