using System;
using System.IO;
using PruebasPatrones.P24_Repository.BLL;
using PruebasPatrones.P24_Repository.DAL;
using PruebasPatrones.P24_Repository.Domain;

namespace PruebasPatrones.P24_Repository.UI
{
    public static class P24_Repository_DemoRepository
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 24. REPOSITORY + FACTORY (Arquitectura / acceso a datos) ===");

            // 1. Composición: la UI pide un repositorio a la Factory (según App.config) y lo inyecta en la BLL
            try
            {
                P24_Repository_IProductoRepository repoConfigurado = P24_Repository_RepositoryFactory.CrearDesdeConfiguracion();
                Console.WriteLine("Repositorio elegido por App.config: " + repoConfigurado.GetType().Name);
            }
            catch (Exception ex)   // p. ej. un valor inválido en App.config
            {
                Console.WriteLine("Error de configuración: " + ex.Message);
            }

            // 2. El MISMO código de negocio se ejecuta con cada implementación
            Console.WriteLine("-- BLL usando repositorio en MEMORIA --");
            UsarBLL(new P24_Repository_ProductoBLL(P24_Repository_RepositoryFactory.Crear(P24_Repository_TipoPersistencia.Memoria)));

            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "p24_productos_demo.txt");
            if (File.Exists(ruta)) File.Delete(ruta);   // empezar limpio para que la demo sea repetible

            Console.WriteLine("-- BLL usando repositorio en ARCHIVO --");
            UsarBLL(new P24_Repository_ProductoBLL(P24_Repository_RepositoryFactory.Crear(P24_Repository_TipoPersistencia.Archivo, ruta)));

            // 3. Persistencia: un repositorio NUEVO sobre el mismo archivo encuentra los datos guardados
            Console.WriteLine("-- Nueva instancia leyendo el mismo archivo --");
            var otraBll = new P24_Repository_ProductoBLL(P24_Repository_RepositoryFactory.Crear(P24_Repository_TipoPersistencia.Archivo, ruta));
            foreach (P24_Repository_Producto p in otraBll.Listar())
                Console.WriteLine("  " + p);
            Console.WriteLine("Contenido del archivo:");
            foreach (string linea in File.ReadAllLines(ruta))
                Console.WriteLine("  " + linea);

            File.Delete(ruta);
        }

        private static void UsarBLL(P24_Repository_ProductoBLL bll)
        {
            Console.WriteLine(bll.Alta(1, "Mouse", 15000m));
            Console.WriteLine(bll.Alta(2, "Teclado", 42000m));
            Console.WriteLine(bll.Alta(3, "Auriculares", 30000m));
            Console.WriteLine(bll.Alta(1, "Mouse repetido", 1m));        // regla: id duplicado
            Console.WriteLine(bll.AumentarPrecio(2, 10m));
            Console.WriteLine(bll.AumentarPrecio(2, 80m));               // regla: aumento máximo
            Console.WriteLine(bll.Baja(3));
            Console.WriteLine($"Catálogo: {string.Join(", ", bll.Listar())} | Valor total: ${bll.ValorTotalCatalogo():N2}");
        }
    }
}
