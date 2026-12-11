using System;
using System.Collections.Generic;
using Domain.Componentes;

namespace BLL.Builders
{
    /// <summary>
    /// Guarda las piezas elegidas y valida la compatibilidad antes de construir.
    /// Los builders concretos solo deciden QUÉ representación producen.
    /// </summary>
    public abstract class EquipoBuilderBase : IEquipoBuilder
    {
        protected string Nombre { get; private set; } = "Equipo";
        protected Procesador Procesador { get; private set; }
        protected PlacaMadre PlacaMadre { get; private set; }
        protected List<ModuloMemoria> Memorias { get; } = new List<ModuloMemoria>();
        protected List<Almacenamiento> Discos { get; } = new List<Almacenamiento>();
        protected PlacaVideo PlacaVideo { get; private set; }
        protected Fuente Fuente { get; private set; }
        protected Gabinete Gabinete { get; private set; }

        public IEquipoBuilder Reiniciar(string nombre)
        {
            Nombre = string.IsNullOrWhiteSpace(nombre) ? "Equipo" : nombre;
            Procesador = null;
            PlacaMadre = null;
            Memorias.Clear();
            Discos.Clear();
            PlacaVideo = null;
            Fuente = null;
            Gabinete = null;
            return this;
        }

        public IEquipoBuilder ConProcesador(Procesador procesador)
        {
            Procesador = procesador ?? throw new ArgumentNullException(nameof(procesador));
            return this;
        }

        public IEquipoBuilder ConPlacaMadre(PlacaMadre placa)
        {
            PlacaMadre = placa ?? throw new ArgumentNullException(nameof(placa));
            return this;
        }

        public IEquipoBuilder AgregarMemoria(ModuloMemoria modulo, int cantidad = 1)
        {
            if (modulo == null) throw new ArgumentNullException(nameof(modulo));
            if (cantidad < 1) throw new ArgumentException("La cantidad debe ser al menos 1.", nameof(cantidad));
            for (int i = 0; i < cantidad; i++)
                Memorias.Add(modulo);
            return this;
        }

        public IEquipoBuilder AgregarAlmacenamiento(Almacenamiento disco)
        {
            Discos.Add(disco ?? throw new ArgumentNullException(nameof(disco)));
            return this;
        }

        public IEquipoBuilder ConPlacaVideo(PlacaVideo placa)
        {
            PlacaVideo = placa;   // opcional: null = sin placa de video
            return this;
        }

        public IEquipoBuilder ConFuente(Fuente fuente)
        {
            Fuente = fuente ?? throw new ArgumentNullException(nameof(fuente));
            return this;
        }

        public IEquipoBuilder ConGabinete(Gabinete gabinete)
        {
            Gabinete = gabinete ?? throw new ArgumentNullException(nameof(gabinete));
            return this;
        }

        /// <summary>Lo llama cada Construir(): ningún builder entrega un equipo incompatible.</summary>
        protected void Validar()
            => ValidadorCompatibilidad.Validar(Procesador, PlacaMadre, Memorias, Discos, PlacaVideo, Fuente, Gabinete);
    }
}
