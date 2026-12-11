using System.Collections.Generic;
using System.Linq;
using Domain;
using Domain.Componentes;

namespace BLL.Builders
{
    /// <summary>
    /// BUILDER CONCRETO 2: con los MISMOS pasos produce otra representación, un presupuesto.
    /// Agrupa piezas repetidas, suma el armado y calcula el IVA.
    /// </summary>
    public class PresupuestoBuilder : EquipoBuilderBase
    {
        private readonly decimal _costoArmado;
        private readonly decimal _alicuotaIva;

        public PresupuestoBuilder(decimal costoArmado, decimal alicuotaIva)
        {
            _costoArmado = costoArmado;
            _alicuotaIva = alicuotaIva;
        }

        public Presupuesto Construir()
        {
            Validar();
            var piezas = new List<Componente> { Procesador, PlacaMadre };
            piezas.AddRange(Memorias);
            piezas.AddRange(Discos);
            if (PlacaVideo != null) piezas.Add(PlacaVideo);
            piezas.Add(Fuente);
            piezas.Add(Gabinete);

            List<LineaPresupuesto> lineas = piezas
                .GroupBy(p => p.Codigo)
                .Select(g => new LineaPresupuesto($"{g.First().Categoria}: {g.First().Descripcion}", g.Count(), g.First().Precio))
                .ToList();
            lineas.Add(new LineaPresupuesto("Armado y prueba", 1, _costoArmado));

            var presupuesto = new Presupuesto($"Presupuesto - {Nombre}", lineas, _alicuotaIva);
            Reiniciar(null);
            return presupuesto;
        }
    }
}
