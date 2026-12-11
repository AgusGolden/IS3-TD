using System;
using System.Collections.Generic;
using DOMAIN.Entities;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICES.Adapter
{
    public class ExportadorCSV : IExportador
    {
        public void Exportar(IEnumerable<Pedido> pedidos, string rutaArchivo)
        {
            using (var writer = new StreamWriter(rutaArchivo))
            {
                writer.WriteLine("Id,Cliente,Fecha,Estado,Progreso");

                foreach (var p in pedidos)
                {
                    writer.WriteLine($"{p.Id},{p.Cliente},{p.Fecha},{p.Estado.NombreEstado},{p.Progreso}");
                }
            }
        }
    }
}

