using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class VentaDAL
    {
        private static readonly List<(string Evento, string Butaca, decimal Precio)> _tabla = new List<(string, string, decimal)>();

        public void Insertar(string evento, string butaca, decimal precio) => _tabla.Add((evento, butaca, precio));

        public decimal Recaudado(string evento) => _tabla.Where(v => v.Evento == evento).Sum(v => v.Precio);

        public int Cantidad(string evento) => _tabla.Count(v => v.Evento == evento);
    }
}
