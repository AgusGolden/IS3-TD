using System;
using System.Collections.Generic;

namespace Domain
{
    public enum EstadoLote
    {
        Abierto,
        Adjudicado,
        Desierto
    }

    public class Lote
    {
        private readonly List<Oferta> _ofertas = new List<Oferta>();

        public Lote(string codigo, string descripcion, decimal precioBase, DateTime cierre)
        {
            if (precioBase <= 0) throw new ArgumentException("El precio base debe ser positivo.");
            Codigo = codigo;
            Descripcion = descripcion;
            PrecioBase = precioBase;
            Cierre = cierre;
            Estado = EstadoLote.Abierto;
        }

        public string Codigo { get; }
        public string Descripcion { get; }
        public decimal PrecioBase { get; }
        public DateTime Cierre { get; private set; }
        public EstadoLote Estado { get; private set; }
        public IReadOnlyList<Oferta> Ofertas => _ofertas;
        public Oferta MejorOferta => _ofertas.Count == 0 ? null : _ofertas[_ofertas.Count - 1];

        public void RegistrarOferta(Oferta oferta)
        {
            if (Estado != EstadoLote.Abierto) throw new InvalidOperationException($"El lote {Codigo} está {Estado}.");
            if (MejorOferta != null && oferta.Monto <= MejorOferta.Monto)
                throw new InvalidOperationException("La oferta debe superar a la mejor.");
            _ofertas.Add(oferta);
        }

        public void ExtenderCierre(DateTime nuevoCierre)
        {
            if (nuevoCierre > Cierre) Cierre = nuevoCierre;
        }

        public void Cerrar()
        {
            if (Estado != EstadoLote.Abierto) throw new InvalidOperationException($"El lote {Codigo} ya está {Estado}.");
            Estado = MejorOferta == null ? EstadoLote.Desierto : EstadoLote.Adjudicado;
        }
    }
}
