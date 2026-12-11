using System;
using PruebasPatrones.P01_Singleton.BLL;
using PruebasPatrones.P01_Singleton.Services;

namespace PruebasPatrones.P01_Singleton.UI
{
    public static class P01_Singleton_DemoSingleton
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 01. SINGLETON (Creacional) ===");
    
            // Dos accesos independientes deben devolver la misma referencia.
            P01_Singleton_ConfiguracionSistema config1 = P01_Singleton_ConfiguracionSistema.Instancia;
            P01_Singleton_ConfiguracionSistema config2 = P01_Singleton_ConfiguracionSistema.Instancia;
    
            Console.WriteLine("Empresa: " + config1.NombreEmpresa);
            Console.WriteLine("¿config1 y config2 son la misma instancia?: " + ReferenceEquals(config1, config2));
    
            // El cambio temporal muestra que ambas variables apuntan al mismo estado global.
            decimal ivaOriginal = config1.PorcentajeIva;
            config1.PorcentajeIva = 10.5m;
            var bll = new P01_Singleton_FacturacionBLL();
            Console.WriteLine("IVA actual leído desde config2: " + config2.PorcentajeIva + "%");
            Console.WriteLine("Total sobre $1000 calculado en BLL: $" + bll.CalcularTotalConIva(1000m).ToString("N2"));
            config1.PorcentajeIva = ivaOriginal;
        }
    }
}
