using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Dao;
using Domain.Operaciones;

namespace DAL.Memoria
{
    internal sealed class OperacionDaoMemoria : IOperacionDao
    {
        private readonly AlmacenMemoria _almacen;

        public OperacionDaoMemoria(AlmacenMemoria almacen)
        {
            _almacen = almacen;
        }

        public void Insertar(Operacion operacion)
        {
            if (operacion == null)
                throw new ArgumentNullException(nameof(operacion));

            lock (_almacen.Candado)
                _almacen.Operaciones.Add(operacion);
        }

        public IReadOnlyList<Operacion> ObtenerPorCuenta(string identificadorCuenta)
        {
            lock (_almacen.Candado)
                return _almacen.Operaciones
                               .Where(o => o.Involucra(identificadorCuenta))
                               .OrderBy(o => o.Fecha)
                               .ToList();
        }
    }
}
