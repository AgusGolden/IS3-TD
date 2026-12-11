using System;

namespace Domain
{
    public class Usuario
    {
        public Usuario(string nombre, Permiso permisos)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));

            Nombre = nombre;
            Permisos = permisos;
        }

        public string Nombre { get; }
        public Permiso Permisos { get; }

        public bool Puede(Permiso permiso) => (Permisos & permiso) == permiso;
    }
}
