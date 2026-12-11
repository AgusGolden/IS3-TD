namespace Domain.Bienes
{
    /// <summary>ELEMENT: todo bien sabe "aceptar" a un visitante (primer despacho: según el tipo real del bien).</summary>
    public abstract class Bien
    {
        protected Bien(string descripcion)
        {
            Descripcion = descripcion;
        }

        public string Descripcion { get; }

        public abstract void Aceptar(IVisitanteBien visitante);
    }
}
