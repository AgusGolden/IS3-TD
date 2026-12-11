using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IBoletoRepository : IGenericRepository<Domain.Boleto>
    {
        Boleto Create(Boleto entity, Guid idVenta);
        List<Domain.Boleto> ListarBoletosPorVenta(Guid idVenta);
    }
}
