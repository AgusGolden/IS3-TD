using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    /// <summary>Movimientos importados, en memoria. La clave única es (banco, referencia).</summary>
    public class MovimientoDAL
    {
        private static readonly List<Movimiento> _tabla = new List<Movimiento>();

        public bool Existe(string banco, string referencia)
            => _tabla.Any(m => m.Banco == banco && m.Referencia == referencia);

        public void Insertar(Movimiento movimiento) => _tabla.Add(movimiento);

        public IReadOnlyList<Movimiento> ObtenerTodos()
            => _tabla.OrderBy(m => m.Fecha).ThenBy(m => m.Banco).ToList();
    }
}
