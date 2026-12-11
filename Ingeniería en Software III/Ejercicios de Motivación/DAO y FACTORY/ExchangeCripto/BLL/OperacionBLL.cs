using System;
using System.Collections.Generic;
using Services.Cotizacion;
using Domain;
using Domain.Cuentas;
using Domain.Dao;
using Domain.Operaciones;

namespace BLL
{
    /// <summary>
    /// Depósitos, transferencias y conversiones. Valida todo ANTES de modificar
    /// saldos, persiste las cuentas afectadas y registra la operación.
    /// </summary>
    public class OperacionBLL
    {
        private readonly ICuentaDao _cuentas;
        private readonly IOperacionDao _operaciones;
        private readonly ICotizacionService _cotizacion;

        public OperacionBLL(IDaoFactory factory, ICotizacionService cotizacion)
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            _cuentas = factory.CrearCuentaDao();
            _operaciones = factory.CrearOperacionDao();
            _cotizacion = cotizacion ?? throw new ArgumentNullException(nameof(cotizacion));
        }

        public Deposito Depositar(string cuentaId, decimal monto)
        {
            Cuenta cuenta = Obtener(cuentaId);

            cuenta.Acreditar(monto);
            _cuentas.Actualizar(cuenta);

            var deposito = new Deposito(DateTime.Now, cuenta.Identificador, monto, cuenta.Moneda);
            _operaciones.Insertar(deposito);
            return deposito;
        }

        public Transferencia Transferir(string origenId, string destinoId, decimal monto)
        {
            Cuenta origen = Obtener(origenId);
            Cuenta destino = Obtener(destinoId);

            if (origen.Identificador == destino.Identificador)
                throw new InvalidOperationException("No se puede transferir a la misma cuenta.");
            if (origen.Moneda != destino.Moneda)
                throw new InvalidOperationException(
                    $"Una transferencia es entre cuentas de la misma moneda ({origen.Moneda} -> {destino.Moneda}). Para cambiar de moneda, usar una conversión.");

            origen.Debitar(monto);      // si no hay saldo, falla acá y no se tocó nada
            destino.Acreditar(monto);
            _cuentas.Actualizar(origen);
            _cuentas.Actualizar(destino);

            var transferencia = new Transferencia(DateTime.Now, origen.Identificador, destino.Identificador, monto, origen.Moneda);
            _operaciones.Insertar(transferencia);
            return transferencia;
        }

        public Conversion Convertir(string origenId, string destinoId, decimal montoOrigen)
        {
            Cuenta origen = Obtener(origenId);
            Cuenta destino = Obtener(destinoId);

            if (origen.Moneda == destino.Moneda)
                throw new InvalidOperationException("Una conversión es entre monedas distintas. Para la misma moneda, usar una transferencia.");

            decimal precio = _cotizacion.PrecioBtcEnPesos();
            decimal montoDestino = destino.Moneda.Truncar(
                origen.Moneda == Moneda.ARS ? montoOrigen / precio : montoOrigen * precio);

            if (montoDestino <= 0)
                throw new InvalidOperationException("El monto es demasiado chico para convertir.");

            origen.Debitar(montoOrigen);
            destino.Acreditar(montoDestino);
            _cuentas.Actualizar(origen);
            _cuentas.Actualizar(destino);

            var conversion = new Conversion(DateTime.Now,
                                            origen.Identificador, montoOrigen, origen.Moneda,
                                            destino.Identificador, montoDestino, destino.Moneda,
                                            precio);
            _operaciones.Insertar(conversion);
            return conversion;
        }

        public IReadOnlyList<Operacion> ConsultarOperaciones(string cuentaId)
            => _operaciones.ObtenerPorCuenta(Obtener(cuentaId).Identificador);

        private Cuenta Obtener(string identificador)
            => _cuentas.ObtenerPorIdentificador(identificador)
               ?? throw new KeyNotFoundException($"No existe la cuenta {identificador}.");
    }
}
