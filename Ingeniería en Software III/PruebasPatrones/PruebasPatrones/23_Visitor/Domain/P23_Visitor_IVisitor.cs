namespace PruebasPatrones.P23_Visitor.Domain
{
    public interface P23_Visitor_IVisitor
    {
        void VisitarElectronico(P23_Visitor_ProductoElectronico electronico);
        void VisitarLibro(P23_Visitor_Libro libro);
    }
}
