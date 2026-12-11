using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.TemplateMethod
{
    public abstract class ProcesoProduccionTemplate
    {
        public void EjecutarProceso(Pedido pedido)
        {
            PrepararMateriales(pedido);
            IniciarMaquinas(pedido);
            ControlarCalidad(pedido);
            FinalizarProduccion(pedido);
        }

        protected abstract void PrepararMateriales(Pedido pedido);
        protected abstract void IniciarMaquinas(Pedido pedido);

        protected virtual void ControlarCalidad(Pedido pedido)
        {
            // Paso opcional – se puede sobrescribir
            Console.WriteLine("Control de calidad básico OK.");
        }

        protected virtual void FinalizarProduccion(Pedido pedido)
        {
            pedido.Estado.Avanzar(); // Termina producción
            pedido.Progreso = 100;
            pedido.Notificar();
        }
    }
}
