using System;

namespace Domain
{
    public class AccesoDenegadoException : Exception
    {
        public AccesoDenegadoException(string usuario, Permiso permisoRequerido, string nombreArchivo)
            : base($"{usuario} no tiene permiso de {permisoRequerido} sobre \"{nombreArchivo}\".")
        {
            Usuario = usuario;
            PermisoRequerido = permisoRequerido;
            NombreArchivo = nombreArchivo;
        }

        public string Usuario { get; }
        public Permiso PermisoRequerido { get; }
        public string NombreArchivo { get; }
    }
}
