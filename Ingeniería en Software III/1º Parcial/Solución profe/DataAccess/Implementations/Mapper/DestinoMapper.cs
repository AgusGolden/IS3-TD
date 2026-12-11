using DataAccess.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Implementations.Mapper
{
    internal class DestinoMapper : IObjectMapper<Destino>
    {
        public Destino Fill(object[] values)
        {
            return new Destino
            {
                Id = (int) values[(int)DestinoColumns.Id],
                Nombre = values[(int)DestinoColumns.Nombre].ToString(),
                TiempoEnDias = (double)values[(int)DestinoColumns.TiempoEnDias]
            };
        }
    }

    internal enum DestinoColumns
    {
        Id = 0,
        Nombre = 1,
        TiempoEnDias = 2
    }
}
