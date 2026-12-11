using System;
using System.Collections.Generic;
using System.IO;
using DOMAIN.Entities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace SERVICES.Adapter
{
    public class ExportadorJSON : IExportador
    {
        public void Exportar(IEnumerable<Pedido> pedidos, string rutaArchivo)
        {
            var json = JsonSerializer.Serialize(pedidos, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(rutaArchivo, json);
        }
    }
}
