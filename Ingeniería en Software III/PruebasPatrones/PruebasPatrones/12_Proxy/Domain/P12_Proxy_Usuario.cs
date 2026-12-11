using System.Collections.Generic;

namespace PruebasPatrones.P12_Proxy.Domain
{
    public class P12_Proxy_Usuario
    {
        public string Nombre { get; set; }
        public HashSet<string> Permisos { get; set; }
    
        public P12_Proxy_Usuario(string nombre, params string[] permisos)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new System.ArgumentException("El nombre es obligatorio.", nameof(nombre));
            Nombre = nombre;
            Permisos = new HashSet<string>(permisos ?? new string[0], System.StringComparer.OrdinalIgnoreCase);
        }
    }
}
