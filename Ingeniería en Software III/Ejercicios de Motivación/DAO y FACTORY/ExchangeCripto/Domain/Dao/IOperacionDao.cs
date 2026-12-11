using System.Collections.Generic;
using Domain.Operaciones;

namespace Domain.Dao
{
    public interface IOperacionDao
    {
        void Insertar(Operacion operacion);
        IReadOnlyList<Operacion> ObtenerPorCuenta(string identificadorCuenta);
    }
}
