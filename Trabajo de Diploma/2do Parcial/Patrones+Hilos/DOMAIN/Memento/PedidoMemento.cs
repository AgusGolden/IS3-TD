using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Memento
{
    public class PedidoMemento
    {
        public Guid Id { get; }
        public string Cliente { get; }
        public double Progreso { get; }
        public string EstadoNombre { get; }

        public PedidoMemento(Guid id, string cliente, double progreso, string estado)
        {
            Id = id;
            Cliente = cliente;
            Progreso = progreso;
            EstadoNombre = estado;
        }
    }

}
