using System;
using Domain;

namespace BLL
{
    /// <summary>
    /// Template Method. Construir() fija el ORDEN de los 8 pasos, que es igual para
    /// cualquier casa; cada subclase solo dice CÓMO se hace cada paso con su material.
    ///
    /// - Paso común (igual para todas): RealizarPlanos.
    /// - Pasos abstractos (cada casa los resuelve): el resto.
    /// - Hooks (LlevaSotano, LlevaSegundoPiso, LlevaPintura): deciden si un paso
    ///   opcional se ejecuta. Por defecto leen los flags elegidos al crear la obra;
    ///   una subclase puede redefinirlos si su regla es otra.
    /// </summary>
    public abstract class ConstruccionCasa
    {
        private readonly PasosOpcionales _opcionales;

        protected ConstruccionCasa(PasosOpcionales opcionales)
        {
            _opcionales = opcionales;
        }

        public abstract string TipoCasa { get; }

        /// <summary>El método plantilla. No es virtual: las subclases no pueden alterar el orden.</summary>
        public Casa Construir()
        {
            var casa = new Casa(TipoCasa);

            casa.RegistrarEtapa("Planos", RealizarPlanos());
            casa.RegistrarEtapa("Cimientos", ConstruirCimientos());
            Opcional(casa, "Sótano", LlevaSotano(), ConstruirSotano);
            casa.RegistrarEtapa("Primer piso", ConstruirPrimerPiso());
            Opcional(casa, "Segundo piso", LlevaSegundoPiso(), ConstruirSegundoPiso);
            casa.RegistrarEtapa("Techo", ColocarTecho());
            casa.RegistrarEtapa("Acabados", ColocarAcabados());
            Opcional(casa, "Pintura", LlevaPintura(), Pintar);

            return casa;
        }

        // Paso común: igual para cualquier tipo de casa.
        private string RealizarPlanos() => "Planos generales aprobados";

        // Pasos que cada tipo de casa resuelve a su manera.
        protected abstract string ConstruirCimientos();
        protected abstract string ConstruirSotano();
        protected abstract string ConstruirPrimerPiso();
        protected abstract string ConstruirSegundoPiso();
        protected abstract string ColocarTecho();
        protected abstract string ColocarAcabados();
        protected abstract string Pintar();

        // Hooks: puntos de decisión con comportamiento por defecto.
        protected virtual bool LlevaSotano() => _opcionales.HasFlag(PasosOpcionales.Sotano);
        protected virtual bool LlevaSegundoPiso() => _opcionales.HasFlag(PasosOpcionales.SegundoPiso);
        protected virtual bool LlevaPintura() => _opcionales.HasFlag(PasosOpcionales.Pintura);

        private static void Opcional(Casa casa, string nombre, bool corresponde, Func<string> paso)
        {
            if (corresponde)
                casa.RegistrarEtapa(nombre, paso());
            else
                casa.RegistrarEtapaOmitida(nombre);
        }
    }
}
