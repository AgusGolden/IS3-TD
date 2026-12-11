namespace PruebasPatrones.P05_Prototype.Domain
{
    // Prototype: toda figura sabe clonarse a sí misma
    public abstract class P05_Prototype_Figura
    {
        public string Color { get; set; }
        public int PosX { get; set; }
        public int PosY { get; set; }
        public P05_Prototype_Estilo Estilo { get; set; }

        // Operación del patrón: cada figura concreta devuelve una copia independiente de sí misma
        public abstract P05_Prototype_Figura Clonar();

        // Copia SUPERFICIAL: copia los valores, pero las referencias (Estilo) quedan COMPARTIDAS con el original
        public P05_Prototype_Figura ClonarSuperficial()
        {
            return (P05_Prototype_Figura)MemberwiseClone();
        }

        // Copia PROFUNDA: además de copiar los valores, duplica los objetos referenciados
        protected P05_Prototype_Figura ClonarProfundo()
        {
            var copia = (P05_Prototype_Figura)MemberwiseClone();
            if (Estilo != null)
                copia.Estilo = Estilo.Clonar();
            return copia;
        }
    }
}
