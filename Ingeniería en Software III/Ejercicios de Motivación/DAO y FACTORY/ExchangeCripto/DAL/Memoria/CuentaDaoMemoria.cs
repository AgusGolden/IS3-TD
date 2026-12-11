using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Cuentas;
using Domain.Dao;

namespace DAL.Memoria
{
    internal sealed class CuentaDaoMemoria : ICuentaDao
    {
        private readonly AlmacenMemoria _almacen;

        public CuentaDaoMemoria(AlmacenMemoria almacen)
        {
            _almacen = almacen;
        }

        public void Insertar(Cuenta cuenta)
        {
            if (cuenta == null)
                throw new ArgumentNullException(nameof(cuenta));

            lock (_almacen.Candado)
            {
                if (_almacen.Cuentas.ContainsKey(cuenta.Identificador))
                    throw new InvalidOperationException($"Ya existe una cuenta con identificador {cuenta.Identificador}.");
                _almacen.Cuentas.Add(cuenta.Identificador, cuenta);
            }
        }

        public void Actualizar(Cuenta cuenta)
        {
            if (cuenta == null)
                throw new ArgumentNullException(nameof(cuenta));

            lock (_almacen.Candado)
            {
                if (!_almacen.Cuentas.ContainsKey(cuenta.Identificador))
                    throw new InvalidOperationException($"No existe la cuenta {cuenta.Identificador}.");
                _almacen.Cuentas[cuenta.Identificador] = cuenta;
            }
        }

        public Cuenta ObtenerPorIdentificador(string identificador)
        {
            lock (_almacen.Candado)
                return identificador != null && _almacen.Cuentas.TryGetValue(identificador, out Cuenta c) ? c : null;
        }

        public IReadOnlyList<Cuenta> ObtenerTodas()
        {
            lock (_almacen.Candado)
                return _almacen.Cuentas.Values.ToList();
        }
    }
}
