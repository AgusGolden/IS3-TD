using System;
using PruebasPatrones.P23_Visitor.Domain;

namespace PruebasPatrones.P23_Visitor.BLL
{
    // Operación 1: calcular impuestos diferenciados sin tocar las clases de Domain
    public class P23_Visitor_CalculadoraImpuestoVisitor : P23_Visitor_IVisitor
    {
        public decimal TotalImpuestos { get; private set; }
        public System.Collections.Generic.IList<string> Resultados { get; private set; } = new System.Collections.Generic.List<string>();
    
        public void VisitarElectronico(P23_Visitor_ProductoElectronico electronico)
        {
            decimal impuesto = electronico.Precio * 0.21m; // 21% IVA
            TotalImpuestos += impuesto;
            Resultados.Add($"[Impuesto 21%] {electronico.Nombre}: ${impuesto:N2}");
        }
    
        public void VisitarLibro(P23_Visitor_Libro libro)
        {
            decimal impuesto = 0m; // Libros exentos de IVA
            TotalImpuestos += impuesto;
            Resultados.Add($"[Exento 0%] {libro.Titulo}: ${impuesto:N2}");
        }
    }
}
