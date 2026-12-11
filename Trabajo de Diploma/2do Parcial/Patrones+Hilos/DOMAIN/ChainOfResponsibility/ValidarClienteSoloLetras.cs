using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.ChainOfResponsibility
{
    public class ValidarClienteSoloLetras : ValidadorPedido
    {
        public override void Procesar(Pedido pedido)
        {
            if (!pedido.Cliente.All(char.IsLetter))
                throw new Exception("El nombre del cliente solo debe contener letras.");

            _siguiente?.Procesar(pedido);
        }
    }
}