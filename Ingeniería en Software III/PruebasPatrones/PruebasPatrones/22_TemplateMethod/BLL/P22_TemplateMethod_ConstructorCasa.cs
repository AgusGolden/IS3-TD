using System.Collections.Generic;
using PruebasPatrones.P22_TemplateMethod.Domain;

namespace PruebasPatrones.P22_TemplateMethod.BLL
{
    // AbstractClass: fija el ORDEN de los pasos en Construir(); las subclases solo completan los pasos.
    public abstract class P22_TemplateMethod_ConstructorCasa
    {
        // TEMPLATE METHOD: no es virtual, así ninguna subclase puede alterar la secuencia
        public IList<string> Construir(P22_TemplateMethod_OpcionesCasa opciones)
        {
            var pasos = new List<string>();
            pasos.Add(RealizarPlanos());
            pasos.Add(ConstruirCimientos());
            if (opciones.HasFlag(P22_TemplateMethod_OpcionesCasa.Sotano))
                pasos.Add(ConstruirSotano());
            pasos.Add(ConstruirPrimerPiso());
            if (opciones.HasFlag(P22_TemplateMethod_OpcionesCasa.SegundoPiso))
                pasos.Add(ConstruirSegundoPiso());
            pasos.Add(ColocarTecho());
            pasos.Add(ColocarAcabados());
            if (opciones.HasFlag(P22_TemplateMethod_OpcionesCasa.Pintura))
                pasos.Add(Pintar());
            pasos.Add(InspeccionFinal());
            return pasos;
        }

        // 1) Paso COMÚN: igual para todas las casas, implementado acá
        private string RealizarPlanos()
        {
            return "1. Realizando los planos arquitectónicos (común).";
        }

        // 2) Pasos ABSTRACTOS: cada tipo de casa está obligado a implementarlos
        protected abstract string ConstruirCimientos();
        protected abstract string ConstruirSotano();
        protected abstract string ConstruirPrimerPiso();
        protected abstract string ConstruirSegundoPiso();
        protected abstract string ColocarTecho();
        protected abstract string ColocarAcabados();
        protected abstract string Pintar();

        // 3) HOOK: tiene comportamiento por defecto; la subclase lo redefine SOLO si quiere
        protected virtual string InspeccionFinal()
        {
            return "9. Inspección final estándar.";
        }
    }
}
