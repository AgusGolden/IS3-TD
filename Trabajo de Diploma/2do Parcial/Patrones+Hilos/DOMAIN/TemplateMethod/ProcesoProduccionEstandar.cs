using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.TemplateMethod
{
    public class ProcesoProduccionEstandar : ProcesoProduccionTemplate
    {
        protected override void PrepararMateriales(Pedido pedido)
        {
            Console.WriteLine($"Preparando materiales para {pedido.Cliente}...");
        }

        protected override void IniciarMaquinas(Pedido pedido)
        {
            Console.WriteLine("Producción iniciada en línea automática.");
        }

        protected override void ControlarCalidad(Pedido pedido)
        {
            Console.WriteLine("Realizando control de calidad final...");
        }
    }

}
