using SERVICES.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICES.Command
{
    public class IniciarProduccionCommand : ICommand
    {
        private readonly IPedidoService _service;
        private readonly Guid _pedidoId;

        public IniciarProduccionCommand(IPedidoService service, Guid pedidoId)
        {
            _service = service;
            _pedidoId = pedidoId;
        }

        public void Ejecutar()
        {
            _service.IniciarProduccion(_pedidoId);
        }

        public void Deshacer()
        {
            _service.CancelarProduccion(_pedidoId);
        }
    }
}
