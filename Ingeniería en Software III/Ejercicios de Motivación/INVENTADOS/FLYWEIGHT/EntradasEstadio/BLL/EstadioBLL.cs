using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using Domain;

namespace BLL
{
    public class EstadioBLL
    {
        private readonly SectorFactory _factory;
        private readonly SectorDAL _sectores = new SectorDAL();
        private readonly VentaDAL _ventas = new VentaDAL();
        private readonly Dictionary<string, Butaca> _butacas = new Dictionary<string, Butaca>();

        public EstadioBLL(SectorFactory factory)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            foreach (DefinicionSector def in _sectores.ObtenerTodos())
                for (int fila = 1; fila <= def.Filas; fila++)
                    for (int numero = 1; numero <= def.ButacasPorFila; numero++)
                    {
                        // Cada butaca pide su sector a la factory: todas las del mismo sector reciben el MISMO objeto.
                        var butaca = new Butaca(_factory.Obtener(def.Nombre), fila, numero);
                        _butacas.Add(Clave(def.Nombre, fila, numero), butaca);
                    }
        }

        public int CantidadButacas => _butacas.Count;

        public IEnumerable<Butaca> Butacas => _butacas.Values;

        public Butaca Obtener(string sector, int fila, int numero)
            => _butacas.TryGetValue(Clave(sector, fila, numero), out Butaca b)
                ? b
                : throw new KeyNotFoundException($"No existe la butaca {sector} F{fila} N{numero}.");

        public decimal Vender(Evento evento, string sector, int fila, int numero)
        {
            Butaca butaca = Obtener(sector, fila, numero);
            butaca.Vender();
            decimal precio = butaca.Precio(evento);
            _ventas.Insertar(evento.Nombre, butaca.ToString(), precio);
            return precio;
        }

        /// <summary>Vende las primeras N butacas libres de un sector (venta general sin numerar).</summary>
        public decimal VenderGeneral(Evento evento, string sector, int cantidad)
        {
            List<Butaca> libres = _butacas.Values.Where(b => b.Sector.Nombre == sector && !b.Vendida).Take(cantidad).ToList();
            if (libres.Count < cantidad)
                throw new InvalidOperationException($"En {sector} quedan {libres.Count} lugares y se piden {cantidad}.");
            decimal total = 0;
            foreach (Butaca b in libres)
                total += Vender(evento, sector, b.Fila, b.Numero);
            return total;
        }

        public decimal Recaudado(Evento evento) => _ventas.Recaudado(evento.Nombre);

        private static string Clave(string sector, int fila, int numero) => $"{sector}|{fila}|{numero}";
    }
}
