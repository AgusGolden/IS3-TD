namespace Domain.Compras
{
    /// <summary>Una promoción tal como la carga Marketing: la condición es TEXTO en el lenguaje de reglas.</summary>
    public class ReglaPromocion
    {
        public ReglaPromocion(string nombre, string condicion, decimal descuento, bool acumulable)
        {
            Nombre = nombre;
            Condicion = condicion;
            Descuento = descuento;
            Acumulable = acumulable;
        }

        public string Nombre { get; }
        public string Condicion { get; }
        public decimal Descuento { get; }
        public bool Acumulable { get; }
    }
}
