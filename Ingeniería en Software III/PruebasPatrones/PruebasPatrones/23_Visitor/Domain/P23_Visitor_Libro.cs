namespace PruebasPatrones.P23_Visitor.Domain
{
    public class P23_Visitor_Libro : P23_Visitor_IElementoComercial
    {
        public string Titulo { get; set; }
        public decimal Precio { get; set; }
    
        public void Aceptar(P23_Visitor_IVisitor visitor)
        {
            visitor.VisitarLibro(this);
        }
    }
}
