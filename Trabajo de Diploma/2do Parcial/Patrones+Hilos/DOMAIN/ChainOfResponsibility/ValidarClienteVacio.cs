using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.ChainOfResponsibility
{
    public class ValidarClienteVacio : ValidadorPedido
    {
        public override void Procesar(Pedido pedido)
        {
            if (string.IsNullOrWhiteSpace(pedido.Cliente))
                throw new Exception("El cliente no puede estar vacío.");

            _siguiente?.Procesar(pedido);
        }
    }
}
