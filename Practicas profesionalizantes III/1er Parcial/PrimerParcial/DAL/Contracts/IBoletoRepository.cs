using Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IBoletoRepository<T>
    {

        void Add(T entity, TipoBoletoEnum tipo);

        DataTable GetById(int numero);

        void Update(object[] fila);

        DataTable GetAll();

        void Delete(object[] fila);
        
    }
}
