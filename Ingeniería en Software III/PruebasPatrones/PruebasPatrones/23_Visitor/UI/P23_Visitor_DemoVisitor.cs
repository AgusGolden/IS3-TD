using System;
using System.Collections.Generic;
using PruebasPatrones.P23_Visitor.BLL;
using PruebasPatrones.P23_Visitor.Domain;

namespace PruebasPatrones.P23_Visitor.UI
{
    public static class P23_Visitor_DemoVisitor
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 23. VISITOR (Comportamiento) ===");
    
            var carrito = new List<P23_Visitor_IElementoComercial>
            {
                new P23_Visitor_ProductoElectronico { Nombre = "Monitor 24\"", Precio = 200000m },
                new P23_Visitor_Libro { Titulo = "Patrones de Diseño", Precio = 35000m }
            };
    
            var calcImpuestos = new P23_Visitor_CalculadoraImpuestoVisitor();
            var exportador = new P23_Visitor_ExportadorTextoVisitor();
    
            foreach (P23_Visitor_IElementoComercial item in carrito)
                item.Aceptar(calcImpuestos);
    
            foreach (string resultado in calcImpuestos.Resultados)
                Console.WriteLine(resultado);
    
            Console.WriteLine("Total impuestos: $" + calcImpuestos.TotalImpuestos.ToString("N2"));
    
            foreach (P23_Visitor_IElementoComercial item in carrito)
                item.Aceptar(exportador);
    
            foreach (string resultado in exportador.Resultados)
                Console.WriteLine(resultado);
        }
    }
}
