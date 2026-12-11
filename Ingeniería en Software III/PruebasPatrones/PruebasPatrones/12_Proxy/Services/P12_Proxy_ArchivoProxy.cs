using System;
using System.Collections.Generic;

namespace PruebasPatrones.P12_Proxy.Services
{
    // Proxy de Seguridad: controla el acceso antes de delegar en P12_Proxy_ArchivoReal
    public class P12_Proxy_ArchivoProxy : P12_Proxy_IArchivo
    {
        private readonly P12_Proxy_ArchivoReal _archivoReal = new P12_Proxy_ArchivoReal();
        private readonly string _usuarioNombre;
        private readonly ICollection<string> _permisos;
    
        public P12_Proxy_ArchivoProxy(string usuarioNombre, ICollection<string> permisos)
        {
            if (string.IsNullOrWhiteSpace(usuarioNombre)) throw new ArgumentException("El nombre del usuario es obligatorio.", nameof(usuarioNombre));
            if (permisos == null) throw new ArgumentNullException(nameof(permisos));
            _usuarioNombre = usuarioNombre;
            _permisos = new HashSet<string>(permisos, StringComparer.OrdinalIgnoreCase);
        }
    
        public void Leer(string ruta)
        {
            if (!_permisos.Contains("LEER"))
            {
                Console.WriteLine($"[Proxy - ACCESO DENEGADO] '{_usuarioNombre}' no tiene permiso LEER.");
                return;
            }
            _archivoReal.Leer(ruta);
        }
    
        public void Escribir(string ruta, string contenido)
        {
            if (!_permisos.Contains("ESCRIBIR"))
            {
                Console.WriteLine($"[Proxy - ACCESO DENEGADO] '{_usuarioNombre}' no tiene permiso ESCRIBIR.");
                return;
            }
            _archivoReal.Escribir(ruta, contenido);
        }
    
        public void Eliminar(string ruta)
        {
            if (!_permisos.Contains("ELIMINAR"))
            {
                Console.WriteLine($"[Proxy - ACCESO DENEGADO] '{_usuarioNombre}' no tiene permiso ELIMINAR.");
                return;
            }
            _archivoReal.Eliminar(ruta);
        }
    }
}
