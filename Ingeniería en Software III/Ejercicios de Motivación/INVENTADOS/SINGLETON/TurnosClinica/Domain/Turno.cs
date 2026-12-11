using System;

namespace Domain
{
    public class Turno
    {
        public Turno(int id, Paciente paciente, string medico, DateTime inicio, int duracionMinutos, string asignadoPor)
        {
            Id = id;
            Paciente = paciente ?? throw new ArgumentNullException(nameof(paciente));
            Medico = medico;
            Inicio = inicio;
            Fin = inicio.AddMinutes(duracionMinutos);
            AsignadoPor = asignadoPor;
            Estado = EstadoTurno.Asignado;
        }

        public int Id { get; }
        public Paciente Paciente { get; }
        public string Medico { get; }
        public DateTime Inicio { get; }
        public DateTime Fin { get; }
        public string AsignadoPor { get; }
        public EstadoTurno Estado { get; private set; }

        public bool SeSuperponeCon(DateTime inicio, DateTime fin)
            => Estado != EstadoTurno.Cancelado && inicio < Fin && Inicio < fin;

        public void MarcarAtendido()
        {
            if (Estado != EstadoTurno.Asignado)
                throw new InvalidOperationException($"El turno {Id} está {Estado} y no se puede atender.");
            Estado = EstadoTurno.Atendido;
        }

        public void Cancelar()
        {
            if (Estado != EstadoTurno.Asignado)
                throw new InvalidOperationException($"El turno {Id} está {Estado} y no se puede cancelar.");
            Estado = EstadoTurno.Cancelado;
        }
    }
}
