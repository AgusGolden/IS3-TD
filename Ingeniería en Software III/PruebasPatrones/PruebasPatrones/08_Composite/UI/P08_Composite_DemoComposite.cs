using System;
using PruebasPatrones.P08_Composite.BLL;
using PruebasPatrones.P08_Composite.Domain;

namespace PruebasPatrones.P08_Composite.UI
{
    public static class P08_Composite_DemoComposite
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 08. COMPOSITE (Estructural) ===");

            // Hojas: permisos atómicos
            var pVerClientes = new P08_Composite_Patente("VerClientes");
            var pEditarClientes = new P08_Composite_Patente("EditarClientes");
            var pEliminarFacturas = new P08_Composite_Patente("EliminarFacturas");

            // Compuesto: el rol Vendedor agrupa dos patentes
            var familiaVendedor = new P08_Composite_Familia("Rol Vendedor");
            familiaVendedor.Agregar(pVerClientes);
            familiaVendedor.Agregar(pEditarClientes);

            // Compuesto dentro de compuesto: Administrador incluye todo el rol Vendedor + una patente propia
            var familiaAdmin = new P08_Composite_Familia("Rol Administrador");
            familiaAdmin.Agregar(familiaVendedor);
            familiaAdmin.Agregar(pEliminarFacturas);

            Console.WriteLine(familiaAdmin.Mostrar());

            // La BLL pregunta lo mismo a una hoja o a un árbol entero, sin distinguirlos
            var bll = new P08_Composite_SeguridadBLL();
            Mostrar(bll, familiaVendedor, "EliminarFacturas");
            Mostrar(bll, familiaAdmin, "EliminarFacturas");
            Mostrar(bll, familiaAdmin, "VerClientes");   // lo encuentra dentro de la familia Vendedor anidada
            Mostrar(bll, pVerClientes, "VerClientes");   // también funciona con una hoja suelta
        }

        private static void Mostrar(P08_Composite_SeguridadBLL bll, P08_Composite_ComponentePermiso perfil, string permiso)
        {
            Console.WriteLine($"¿'{perfil.Nombre}' tiene permiso '{permiso}'?: {(bll.VerificarAcceso(perfil, permiso) ? "SÍ" : "NO")}");
        }
    }
}
