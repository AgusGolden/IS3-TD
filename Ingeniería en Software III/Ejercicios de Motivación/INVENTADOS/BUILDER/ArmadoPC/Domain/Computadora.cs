using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Componentes;

namespace Domain
{
    /// <summary>
    /// PRODUCTO del Builder. Es inmutable: una vez armada no se le cambian piezas.
    /// Tiene muchas partes, algunas opcionales (placa de video) y otras múltiples (memorias, discos):
    /// un constructor con 8 parámetros es ilegible y no valida compatibilidad, por eso se arma con el builder.
    /// </summary>
    public class Computadora
    {
        public Computadora(string nombre, Procesador procesador, PlacaMadre placaMadre,
            IEnumerable<ModuloMemoria> memorias, IEnumerable<Almacenamiento> discos,
            PlacaVideo placaVideo, Fuente fuente, Gabinete gabinete)
        {
            Nombre = nombre;
            Procesador = procesador ?? throw new ArgumentNullException(nameof(procesador));
            PlacaMadre = placaMadre ?? throw new ArgumentNullException(nameof(placaMadre));
            Memorias = memorias.ToList().AsReadOnly();
            Discos = discos.ToList().AsReadOnly();
            PlacaVideo = placaVideo;
            Fuente = fuente ?? throw new ArgumentNullException(nameof(fuente));
            Gabinete = gabinete ?? throw new ArgumentNullException(nameof(gabinete));
        }

        public string Nombre { get; }
        public Procesador Procesador { get; }
        public PlacaMadre PlacaMadre { get; }
        public IReadOnlyList<ModuloMemoria> Memorias { get; }
        public IReadOnlyList<Almacenamiento> Discos { get; }
        public PlacaVideo PlacaVideo { get; }      // opcional
        public Fuente Fuente { get; }
        public Gabinete Gabinete { get; }

        public int MemoriaTotalGb => Memorias.Sum(m => m.CapacidadGb);
        public int AlmacenamientoTotalGb => Discos.Sum(d => d.CapacidadGb);

        public IEnumerable<Componente> Componentes()
        {
            yield return Procesador;
            yield return PlacaMadre;
            foreach (ModuloMemoria m in Memorias) yield return m;
            foreach (Almacenamiento d in Discos) yield return d;
            if (PlacaVideo != null) yield return PlacaVideo;
            yield return Fuente;
            yield return Gabinete;
        }

        public int ConsumoTotalWatts => Componentes().Sum(c => c.ConsumoWatts);
        public decimal PrecioComponentes => Componentes().Sum(c => c.Precio);
    }
}
