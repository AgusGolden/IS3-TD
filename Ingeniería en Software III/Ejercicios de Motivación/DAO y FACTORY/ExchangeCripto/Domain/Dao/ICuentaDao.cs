using System.Collections.Generic;
using Domain.Cuentas;

namespace Domain.Dao
{
    /// <summary>DAO de cuentas: la BLL persiste a través de esto sin saber dónde se guarda.</summary>
    public interface ICuentaDao
    {
        void Insertar(Cuenta cuenta);
        void Actualizar(Cuenta cuenta);

        /// <summary>Devuelve la cuenta con ese CBU o dirección, o null si no existe.</summary>
        Cuenta ObtenerPorIdentificador(string identificador);

        IReadOnlyList<Cuenta> ObtenerTodas();
    }
}
