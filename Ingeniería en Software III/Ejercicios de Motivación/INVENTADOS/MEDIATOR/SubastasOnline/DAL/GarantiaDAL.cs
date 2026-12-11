using System.Collections.Generic;

namespace DAL
{
    /// <summary>Saldo depositado como garantía por cada postor.</summary>
    public class GarantiaDAL
    {
        private static readonly Dictionary<string, decimal> _tabla = new Dictionary<string, decimal>
        {
            { "Ana", 50000m },
            { "Bruno", 30000m },
            { "Carla", 5000m },
            { "Diego (auto)", 40000m },
            { "Elena (auto)", 40000m },
        };

        public decimal Saldo(string postor) => _tabla.TryGetValue(postor, out decimal s) ? s : 0m;
    }
}
