using Domain;

namespace BLL
{
    /// <summary>Casa de ladrillos en la ciudad.</summary>
    public class ConstruccionCasaLadrillo : ConstruccionCasa
    {
        public ConstruccionCasaLadrillo(PasosOpcionales opcionales) : base(opcionales)
        {
        }

        public override string TipoCasa => "Casa de ladrillo (ciudad)";

        protected override string ConstruirCimientos() => "Platea de hormigón armado";
        protected override string ConstruirSotano() => "Sótano con muros de hormigón y submuración";
        protected override string ConstruirPrimerPiso() => "Muros de ladrillo hueco y losa";
        protected override string ConstruirSegundoPiso() => "Segunda planta de ladrillo sobre losa";
        protected override string ColocarTecho() => "Losa plana con membrana";
        protected override string ColocarAcabados() => "Revoque fino, cerámicos y aberturas de aluminio";
        protected override string Pintar() => "Látex exterior blanco";
    }
}
