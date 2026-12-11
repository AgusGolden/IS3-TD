using System;

namespace Domain
{
    public class Usuario
    {
        public Usuario(string nombreUsuario, string nombreCompleto, Rol rol, string hashClave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException("El nombre de usuario es obligatorio.", nameof(nombreUsuario));

            NombreUsuario = nombreUsuario.Trim().ToLowerInvariant();
            NombreCompleto = nombreCompleto;
            Rol = rol;
            HashClave = hashClave;
        }

        public string NombreUsuario { get; }
        public string NombreCompleto { get; }
        public Rol Rol { get; }
        public string HashClave { get; }
        public int IntentosFallidos { get; private set; }
        public bool Bloqueado { get; private set; }

        public void RegistrarIntentoFallido(int maximoIntentos)
        {
            IntentosFallidos++;
            if (IntentosFallidos >= maximoIntentos)
                Bloqueado = true;
        }

        public void ReiniciarIntentos() => IntentosFallidos = 0;

        public override string ToString() => $"{NombreCompleto} ({Rol})";
    }
}
