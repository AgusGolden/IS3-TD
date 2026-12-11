using System;
using System.Collections.Generic;
using Domain.Cuentas;
using Domain.Dao;

namespace BLL
{
    public class CuentaBLL
    {
        private readonly ICuentaDao _cuentas;

        public CuentaBLL(IDaoFactory factory)
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));
            _cuentas = factory.CrearCuentaDao();
        }

        public CajaAhorro AbrirCajaAhorro(string cbu, string cuit)
        {
            var cuenta = new CajaAhorro(cbu, cuit);
            _cuentas.Insertar(cuenta);
            return cuenta;
        }

        public WalletBtc AbrirWallet(string direccion)
        {
            var cuenta = new WalletBtc(direccion);
            _cuentas.Insertar(cuenta);
            return cuenta;
        }

        public Cuenta Obtener(string identificador)
            => _cuentas.ObtenerPorIdentificador(identificador)
               ?? throw new KeyNotFoundException($"No existe la cuenta {identificador}.");

        public IReadOnlyList<Cuenta> Listar() => _cuentas.ObtenerTodas();
    }
}
