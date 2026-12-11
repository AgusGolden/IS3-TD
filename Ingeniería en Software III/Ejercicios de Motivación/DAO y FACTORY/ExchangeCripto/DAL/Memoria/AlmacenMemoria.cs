using System.Collections.Generic;
using Domain.Cuentas;
using Domain.Operaciones;

namespace DAL.Memoria
{
    /// <summary>
    /// "Base de datos" en memoria. La comparten todos los DAOs que crea una misma
    /// MemoriaDaoFactory, igual que varios DAOs SQL compartirían la misma base.
    /// </summary>
    internal sealed class AlmacenMemoria
    {
        public readonly object Candado = new object();
        public readonly Dictionary<string, Cuenta> Cuentas = new Dictionary<string, Cuenta>();
        public readonly List<Operacion> Operaciones = new List<Operacion>();
    }
}
