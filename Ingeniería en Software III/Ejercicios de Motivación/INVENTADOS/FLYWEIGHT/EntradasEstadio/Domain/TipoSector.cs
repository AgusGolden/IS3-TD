using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    /// <summary>
    /// FLYWEIGHT. Estado INTRÍNSECO: lo que comparten todas las butacas de un sector
    /// (nombre, precio base, beneficios, plano de visión). Es inmutable: si cambiara,
    /// cambiaría para las miles de butacas que lo comparten.
    /// El estado EXTRÍNSECO (fila, número, si está vendida, el evento) llega por parámetro.
    /// </summary>
    public sealed class TipoSector
    {
        private readonly byte[] _planoVision;   // simula un recurso pesado: la imagen de la vista desde el sector

        public TipoSector(string nombre, decimal precioBase, bool techado, IEnumerable<string> beneficios, byte[] planoVision)
        {
            if (precioBase <= 0) throw new ArgumentException("El precio base debe ser positivo.");
            Nombre = nombre;
            PrecioBase = precioBase;
            Techado = techado;
            Beneficios = beneficios.ToList().AsReadOnly();
            _planoVision = (byte[])planoVision.Clone();   // copia defensiva: nadie de afuera lo puede modificar
        }

        public string Nombre { get; }
        public decimal PrecioBase { get; }
        public bool Techado { get; }
        public IReadOnlyList<string> Beneficios { get; }
        public int TamanioPlanoBytes => _planoVision.Length;

        public const int FilasPreferenciales = 5;
        public const decimal RecargoPreferencial = 0.25m;

        /// <summary>Operación del flyweight: recibe el estado extrínseco (fila y evento).</summary>
        public decimal Precio(int fila, Evento evento)
        {
            decimal precio = PrecioBase * evento.Multiplicador;
            if (fila <= FilasPreferenciales)
                precio *= 1 + RecargoPreferencial;
            return decimal.Round(precio, 0);
        }
    }
}
