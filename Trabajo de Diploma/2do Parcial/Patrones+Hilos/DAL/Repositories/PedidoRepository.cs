using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories
{
    public class PedidoRepository : IRepository<Pedido>
    {
        private static readonly PedidoRepository _instancia = new PedidoRepository();
        public static PedidoRepository Instancia => _instancia;

        private readonly List<Pedido> _data = new List<Pedido>();

        private PedidoRepository() { }

        public void Add(Pedido entity) => _data.Add(entity);

        public void Remove(Pedido entity) => _data.Remove(entity);

        public IEnumerable<Pedido> GetAll() => _data.ToList();

        public Pedido GetById(Guid id) => _data.FirstOrDefault(p => p.Id == id);
    }
}
