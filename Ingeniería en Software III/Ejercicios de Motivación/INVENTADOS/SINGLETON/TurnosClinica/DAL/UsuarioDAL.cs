using System;
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    /// <summary>Usuarios en memoria (simula la tabla Usuario). La clave llega ya hasheada.</summary>
    public class UsuarioDAL
    {
        private static readonly List<Usuario> _tabla = new List<Usuario>();

        public void Insertar(Usuario usuario)
        {
            if (_tabla.Any(u => u.NombreUsuario == usuario.NombreUsuario))
                throw new InvalidOperationException($"El usuario '{usuario.NombreUsuario}' ya existe.");
            _tabla.Add(usuario);
        }

        public void Actualizar(Usuario usuario)
        {
            int i = _tabla.FindIndex(u => u.NombreUsuario == usuario.NombreUsuario);
            if (i < 0)
                throw new InvalidOperationException($"El usuario '{usuario.NombreUsuario}' no existe.");
            _tabla[i] = usuario;
        }

        public Usuario ObtenerPorNombre(string nombreUsuario)
            => _tabla.FirstOrDefault(u => u.NombreUsuario == (nombreUsuario ?? string.Empty).Trim().ToLowerInvariant());
    }
}
