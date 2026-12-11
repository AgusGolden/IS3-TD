using System;

namespace Domain
{
    public class Oferta
    {
        public Oferta(string postor, decimal monto, DateTime fecha)
        {
            Postor = postor;
            Monto = monto;
            Fecha = fecha;
        }

        public string Postor { get; }
        public decimal Monto { get; }
        public DateTime Fecha { get; }
    }
}
