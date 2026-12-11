using System;
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class SectorDAL
    {
        public const int TamanioPlano = 2048;

        private static readonly List<DefinicionSector> _tabla = new List<DefinicionSector>
        {
            new DefinicionSector("Palco VIP", 120000m, true, new[] { "Catering", "Estacionamiento", "Acceso preferencial" }, 4, 25),
            new DefinicionSector("Platea techada", 45000m, true, new[] { "Asiento numerado", "Techo" }, 30, 150),
            new DefinicionSector("Platea descubierta", 32000m, false, new[] { "Asiento numerado" }, 30, 150),
            new DefinicionSector("Popular local", 12000m, false, new string[0], 40, 300),
            new DefinicionSector("Popular visitante", 12000m, false, new string[0], 20, 150),
        };

        public IReadOnlyList<DefinicionSector> ObtenerTodos() => _tabla.ToList();

        public DefinicionSector Obtener(string nombre) => _tabla.FirstOrDefault(s => s.Nombre == nombre);

        /// <summary>Simula leer de disco el plano de visión del sector (un recurso pesado).</summary>
        public byte[] LeerPlano(string nombre)
        {
            var plano = new byte[TamanioPlano];
            new Random(nombre.GetHashCode()).NextBytes(plano);
            return plano;
        }
    }
}
