using System;
using System.Collections.Generic;
using System.IO;
using DOMAIN.Entities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICES.Adapter
{
    public interface IExportador
    {
        void Exportar(IEnumerable<Pedido> pedidos, string rutaArchivo);
    }
}
