using System;
using System.Globalization;

namespace Domain
{
    public class Comision
    {
        public Comision(string codigo, Materia materia, DayOfWeek dia, TimeSpan desde, TimeSpan hasta, int cupo)
        {
            if (hasta <= desde) throw new ArgumentException("El horario de la comisión está invertido.");
            if (cupo <= 0) throw new ArgumentException("El cupo debe ser positivo.");
            Codigo = codigo;
            Materia = materia;
            Dia = dia;
            Desde = desde;
            Hasta = hasta;
            Cupo = cupo;
        }

        public string Codigo { get; }
        public Materia Materia { get; }
        public DayOfWeek Dia { get; }
        public TimeSpan Desde { get; }
        public TimeSpan Hasta { get; }
        public int Cupo { get; }
        public int Ocupados { get; private set; }
        public int Libres => Cupo - Ocupados;

        public bool SeSuperponeCon(Comision otra)
            => Dia == otra.Dia && Desde < otra.Hasta && otra.Desde < Hasta;

        public void Reservar()
        {
            if (Libres == 0) throw new InvalidOperationException($"La comisión {Codigo} no tiene cupo.");
            Ocupados++;
        }

        public void Liberar()
        {
            if (Ocupados == 0) throw new InvalidOperationException($"La comisión {Codigo} no tiene lugares ocupados.");
            Ocupados--;
        }

        public string Horario => $"{CultureInfo.GetCultureInfo("es-AR").DateTimeFormat.GetDayName(Dia)} {Desde:hh\\:mm}-{Hasta:hh\\:mm}";
    }
}
