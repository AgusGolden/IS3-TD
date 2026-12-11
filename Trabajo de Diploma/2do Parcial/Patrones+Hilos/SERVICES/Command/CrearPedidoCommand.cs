using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SERVICES.Interfaces;

namespace SERVICES.Command
{
    public class CrearPedidoCommand : ICommand
    {
        private readonly IPedidoService _service;
        private readonly string _cliente;
        private Pedido _pedidoCreado;

        public CrearPedidoCommand(IPedidoService service, string cliente)
        {
            _service = service;
            _cliente = cliente;
        }

        public void Ejecutar()
        {
            _pedidoCreado = _service.CrearPedido(_cliente);
        }

        public void Deshacer()
        {
            if (_pedidoCreado != null)
                _service.EliminarPedido(_pedidoCreado.Id);
        }
    }
}