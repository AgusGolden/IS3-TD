using System;
using PruebasPatrones.P23_Visitor.Domain;

namespace PruebasPatrones.P23_Visitor.BLL
{
    // Operación 2: exportar resumen
    public class P23_Visitor_ExportadorTextoVisitor : P23_Visitor_IVisitor
    {
        public System.Collections.Generic.IList<string> Resultados { get; private set; } = new System.Collections.Generic.List<string>();
    
        public void VisitarElectronico(P23_Visitor_ProductoElectronico electronico)
        {
            string nombre = System.Security.SecurityElement.Escape(electronico.Nombre ?? string.Empty);
            string precio = electronico.Precio.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Resultados.Add($"<Electronico nombre=\"{nombre}\" precio=\"{precio}\" />");
        }
    
        public void VisitarLibro(P23_Visitor_Libro libro)
        {
            string titulo = System.Security.SecurityElement.Escape(libro.Titulo ?? string.Empty);
            string precio = libro.Precio.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Resultados.Add($"<Libro titulo=\"{titulo}\" precio=\"{precio}\" />");
        }
    }
}
