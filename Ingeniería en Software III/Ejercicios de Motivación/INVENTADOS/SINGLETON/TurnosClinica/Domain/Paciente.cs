using System;

namespace Domain
{
    public class Paciente
    {
        public Paciente(string dni, string nombre)
        {
            if (string.IsNullOrWhiteSpace(dni) || dni.Length < 7)
                throw new ArgumentException("DNI inválido.", nameof(dni));
            Dni = dni;
            Nombre = nombre;
        }

        public string Dni { get; }
        public string Nombre { get; }

        public override string ToString() => $"{Nombre} (DNI {Dni})";
    }
}
