using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IVentaRepository : IGenericRepository<Domain.Venta>
    {
        List<Venta> ListarTodas();
    }
}
