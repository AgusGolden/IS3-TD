using System;
using Domain;

namespace BLL
{
    /// <summary>
    /// Proxy de protección. Implementa la misma interfaz que el gestor real,
    /// verifica el permiso del usuario y, solo si lo tiene, delega la llamada.
    /// </summary>
    public class GestorArchivosProxy : IGestorArchivos
    {
        private readonly IGestorArchivos _real;
        private readonly Usuario _usuario;

        public GestorArchivosProxy(IGestorArchivos real, Usuario usuario)
        {
            _real = real ?? throw new ArgumentNullException(nameof(real));
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));
        }

        public string Leer(string nombreArchivo)
        {
            Verificar(Permiso.Lectura, nombreArchivo);
            return _real.Leer(nombreArchivo);
        }

        public void Escribir(string nombreArchivo, string contenido)
        {
            Verificar(Permiso.Escritura, nombreArchivo);
            _real.Escribir(nombreArchivo, contenido);
        }

        public void Eliminar(string nombreArchivo)
        {
            Verificar(Permiso.Eliminacion, nombreArchivo);
            _real.Eliminar(nombreArchivo);
        }

        private void Verificar(Permiso requerido, string nombreArchivo)
        {
            if (!_usuario.Puede(requerido))
                throw new AccesoDenegadoException(_usuario.Nombre, requerido, nombreArchivo);
        }
    }
}
