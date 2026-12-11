using Domain;

namespace BLL
{
    /// <summary>Casa de madera en el bosque.</summary>
    public class ConstruccionCasaMadera : ConstruccionCasa
    {
        public ConstruccionCasaMadera(PasosOpcionales opcionales) : base(opcionales)
        {
        }

        public override string TipoCasa => "Casa de madera (bosque)";

        protected override string ConstruirCimientos() => "Pilotes de madera tratada sobre zapatas";
        protected override string ConstruirSotano() => "Sótano con muros de madera impermeabilizada";
        protected override string ConstruirPrimerPiso() => "Entramado de troncos y tablas machimbradas";
        protected override string ConstruirSegundoPiso() => "Altillo de madera con vigas a la vista";
        protected override string ColocarTecho() => "Techo a dos aguas con tejuelas de madera";
        protected override string ColocarAcabados() => "Barniz marino y aberturas de madera";
        protected override string Pintar() => "Lasur protector color nogal";
    }
}
