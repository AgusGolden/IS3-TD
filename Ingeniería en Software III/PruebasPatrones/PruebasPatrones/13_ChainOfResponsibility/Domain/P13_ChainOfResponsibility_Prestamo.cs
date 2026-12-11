namespace PruebasPatrones.P13_ChainOfResponsibility.Domain
{
    public class P13_ChainOfResponsibility_Prestamo
    {
        public P13_ChainOfResponsibility_Cliente Cliente { get; set; }
        public decimal MontoSolicitado { get; set; }
        public bool Aprobado { get; set; }
        public string AprobadoPor { get; set; }
    }
}
