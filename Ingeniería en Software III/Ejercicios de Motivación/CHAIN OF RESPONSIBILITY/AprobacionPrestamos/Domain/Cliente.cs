using System;

namespace Domain
{
    public class Cliente
    {
        public Cliente(string dni, string nombre)
        {
            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI es obligatorio.", nameof(dni));
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));

            Dni = dni;
            Nombre = nombre;
        }

        public string Dni { get; }
        public string Nombre { get; }
    }
}
