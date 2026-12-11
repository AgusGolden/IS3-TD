using System;

namespace Domain
{
    public class Inscripcion
    {
        public Inscripcion(int legajo, Comision comision, DateTime fecha, string comprobante)
        {
            Legajo = legajo;
            Comision = comision;
            Fecha = fecha;
            Comprobante = comprobante;
        }

        public int Legajo { get; }
        public Comision Comision { get; }
        public DateTime Fecha { get; }
        public string Comprobante { get; }
    }
}
