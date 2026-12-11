using System;
using System.Collections.Generic;
using DAL;
using Domain;

namespace BLL
{
    /// <summary>
    /// FLYWEIGHT FACTORY: entrega SIEMPRE la misma instancia de TipoSector para el mismo nombre.
    /// La primera vez la crea (leyendo la definición y el plano de la DAL); después la reutiliza.
    /// </summary>
    public class SectorFactory
    {
        private readonly Dictionary<string, TipoSector> _pool = new Dictionary<string, TipoSector>();
        private readonly object _lock = new object();
        private readonly SectorDAL _dal = new SectorDAL();

        public int InstanciasCreadas { get; private set; }
        public int Pedidos { get; private set; }

        public TipoSector Obtener(string nombre)
        {
            lock (_lock)
            {
                Pedidos++;
                if (_pool.TryGetValue(nombre, out TipoSector existente))
                    return existente;

                DefinicionSector def = _dal.Obtener(nombre)
                    ?? throw new KeyNotFoundException($"No existe el sector '{nombre}'.");
                var nuevo = new TipoSector(def.Nombre, def.PrecioBase, def.Techado, def.Beneficios, _dal.LeerPlano(def.Nombre));
                _pool.Add(nombre, nuevo);
                InstanciasCreadas++;
                return nuevo;
            }
        }
    }
}
