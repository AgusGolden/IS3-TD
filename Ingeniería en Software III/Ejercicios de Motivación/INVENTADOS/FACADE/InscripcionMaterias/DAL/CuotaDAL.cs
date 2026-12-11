using System.Collections.Generic;

namespace DAL
{
    /// <summary>Cuotas impagas por legajo (lo que en la realidad sería el sistema de tesorería).</summary>
    public class CuotaDAL
    {
        private static readonly Dictionary<int, int> _impagas = new Dictionary<int, int>
        {
            { 1002, 3 },
            { 1003, 1 },
        };

        public int CuotasImpagas(int legajo) => _impagas.TryGetValue(legajo, out int n) ? n : 0;
    }
}
