using System;

namespace Domain
{
    public class RegistroDisparo
    {
        public RegistroDisparo(DateTime fecha, Abono abono, string sensor, string detalle)
        {
            Fecha = fecha;
            Abono = abono;
            Sensor = sensor;
            Detalle = detalle;
        }

        public DateTime Fecha { get; }
        public Abono Abono { get; }
        public string Sensor { get; }
        public string Detalle { get; }
    }
}
