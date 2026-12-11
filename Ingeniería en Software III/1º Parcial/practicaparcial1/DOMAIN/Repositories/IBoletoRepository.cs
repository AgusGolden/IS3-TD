using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Repositories
{
    public interface IBoletoRepository
    {
        bool Agregar(Boleto unBoleto);
        Boleto Buscar(int numeroBoleto);
        bool Eliminar(Boleto unBoleto);
        bool Actualizar(Boleto unBoleto);
        List<Boleto> ListarTodos();
    }
}
