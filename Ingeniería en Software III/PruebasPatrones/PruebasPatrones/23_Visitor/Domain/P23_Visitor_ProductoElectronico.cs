namespace PruebasPatrones.P23_Visitor.Domain
{
    public class P23_Visitor_ProductoElectronico : P23_Visitor_IElementoComercial
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    
        public void Aceptar(P23_Visitor_IVisitor visitor)
        {
            visitor.VisitarElectronico(this);
        }
    }
}
