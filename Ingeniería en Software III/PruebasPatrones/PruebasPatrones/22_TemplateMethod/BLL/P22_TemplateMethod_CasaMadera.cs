using System;
using PruebasPatrones.P22_TemplateMethod.Domain;

namespace PruebasPatrones.P22_TemplateMethod.BLL
{
    public class P22_TemplateMethod_CasaMadera : P22_TemplateMethod_ConstructorCasa
    {
        protected override string ConstruirCimientos() { return "2. Cimientos de pilotes tratados."; }
        protected override string ConstruirSotano() { return "3. Sótano revestido en madera."; }
        protected override string ConstruirPrimerPiso() { return "4. Primer piso de troncos de pino."; }
        protected override string ConstruirSegundoPiso() { return "5. Segundo piso con entrepiso de madera."; }
        protected override string ColocarTecho() { return "6. Techo a dos aguas de tejas asfálticas."; }
        protected override string ColocarAcabados() { return "7. Acabados y aberturas de roble."; }
        protected override string Pintar() { return "8. Barnizado protector para madera."; }
        // Redefine el hook: la madera necesita un control extra
        protected override string InspeccionFinal() { return "9. Inspección final + tratamiento antitermitas."; }
    }
}
