using DOMAIN.Composite;
using DOMAIN.Observer;
using DOMAIN.States;
using System;
using System.Collections.Generic;

namespace DOMAIN.Entities
{
    public class Pedido : ISujetoPedido
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Cliente { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public double Progreso { get; set; }

        public IProducto Producto { get; set; }

        private IPedidoState _estado;
        public IPedidoState Estado
        {
            get => _estado;
            set
            {
                _estado = value;
                Notificar(); // Actualiza UI ante cambios
            }
        }

        private readonly List<IObserverPedido> _observadores = new List<IObserverPedido>();

        public Pedido()
        {
            Estado = new EstadoPendiente(this);
        }

        public void Suscribir(IObserverPedido observer)
        {
            if (!_observadores.Contains(observer))
                _observadores.Add(observer);
        }

        public void Desuscribir(IObserverPedido observer)
        {
            _observadores.Remove(observer);
        }

        public void Notificar()
        {
            foreach (var obs in _observadores)
                obs.Actualizar(this);
        }
    }
}
