namespace PruebasPatrones.P05_Prototype.Domain
{
    // Objeto referenciado por la figura: sirve para ver la diferencia entre copia superficial y profunda
    public class P05_Prototype_Estilo
    {
        public int GrosorBorde { get; set; }
        public string TipoLinea { get; set; }

        public P05_Prototype_Estilo Clonar()
        {
            return (P05_Prototype_Estilo)MemberwiseClone();
        }

        public override string ToString()
        {
            return $"Borde {GrosorBorde}px {TipoLinea}";
        }
    }
}
