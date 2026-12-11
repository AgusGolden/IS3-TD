using System;

namespace PruebasPatrones.P01_Singleton.Services
{
    /// <summary>
    /// Singleton thread-safe: administra la configuración global del sistema.
    /// </summary>
    public sealed class P01_Singleton_ConfiguracionSistema
    {
        // Lazy<T> crea el objeto cuando se usa por primera vez y garantiza una instancia segura entre hilos.
        private static readonly Lazy<P01_Singleton_ConfiguracionSistema> InstanciaDiferida =
            new Lazy<P01_Singleton_ConfiguracionSistema>(() => new P01_Singleton_ConfiguracionSistema(), true);
    
        public string NombreEmpresa { get; set; }
        public decimal PorcentajeIva { get; set; }
        public DateTime FechaInicioInstancia { get; private set; }
    
        // El constructor privado impide crear instancias con new desde otras clases.
        private P01_Singleton_ConfiguracionSistema()
        {
            NombreEmpresa = "SGR Reparaciones S.A.";
            PorcentajeIva = 21m;
            FechaInicioInstancia = DateTime.Now;
        }
    
        // Punto de acceso global: todos los consumidores reciben el mismo objeto.
        public static P01_Singleton_ConfiguracionSistema Instancia
        {
            get { return InstanciaDiferida.Value; }
        }
    }
}
