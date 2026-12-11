using DataAccess.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Implementations.Memory
{
    internal sealed class DestinoRepository : IDestinoRepository
    {
        #region Singleton
        private static readonly DestinoRepository _instance = new DestinoRepository();
        private DestinoRepository() { }
        public static DestinoRepository Current { get => _instance; }
        #endregion

        private static List<Destino> _destinations = new List<Destino>()
        {
            new Destino() { Id = 0, Nombre = "Bariloche", TiempoEnDias = 1 },
            new Destino() { Id = 1, Nombre = "El Calafate", TiempoEnDias= 1.5 },
            new Destino() { Id = 2, Nombre = "Córdoba", TiempoEnDias= 0.5}
        };

        public Destino Create(Destino entity)
        {
            throw new NotImplementedException();
        }

        public List<Destino> GetAll()
        {
            return _destinations;
        }

        public Destino GetById(int id)
        {
            return _destinations.Find(item => item.Id == id);
        }
    }
}
