using System;
using PruebasPatrones.P22_TemplateMethod.Domain;

namespace PruebasPatrones.P22_TemplateMethod.BLL
{
    public class P22_TemplateMethod_CasaLadrillos : P22_TemplateMethod_ConstructorCasa
    {
        protected override string ConstruirCimientos() { return "2. Platea de hormigón armado."; }
        protected override string ConstruirSotano() { return "3. Sótano de mampostería impermeabilizada."; }
        protected override string ConstruirPrimerPiso() { return "4. Primer piso de ladrillo hueco."; }
        protected override string ConstruirSegundoPiso() { return "5. Segundo piso sobre losa de hormigón."; }
        protected override string ColocarTecho() { return "6. Techo de losa con membrana."; }
        protected override string ColocarAcabados() { return "7. Revoque fino y pisos cerámicos."; }
        protected override string Pintar() { return "8. Pintura látex exterior e interior."; }
    }
}
