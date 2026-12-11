using Domain.Dao;

namespace DAL.Memoria
{
    /// <summary>Factory concreta: todos los DAOs que entrega trabajan sobre el mismo almacén en memoria.</summary>
    public sealed class MemoriaDaoFactory : IDaoFactory
    {
        private readonly AlmacenMemoria _almacen = new AlmacenMemoria();

        public ICuentaDao CrearCuentaDao() => new CuentaDaoMemoria(_almacen);

        public IOperacionDao CrearOperacionDao() => new OperacionDaoMemoria(_almacen);
    }
}
