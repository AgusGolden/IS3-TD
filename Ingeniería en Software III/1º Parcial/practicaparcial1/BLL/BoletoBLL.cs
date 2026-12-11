using BLL.FactoryMethod;
using DAL.Factory;
using DOMAIN;
using DOMAIN.Repositories;
using System;
using System.Collections.Generic;

namespace BLL
{
    // Casos de uso de boletos. Mantiene sincronizados la Venta en curso
    // (entidad del dominio) y el repositorio (persistencia).
    public class BoletoBLL
    {
        private readonly IBoletoRepository repositorio;

        public BoletoBLL(IBoletoRepository repositorio)
        {
            if (repositorio == null)
            {
                throw new ArgumentNullException("repositorio");
            }

            this.repositorio = repositorio;
        }

        // El backend concreto lo decide la Factory de DAL segun App.config.
        public static BoletoBLL Crear()
        {
            return new BoletoBLL(BoletoRepositoryFactory.CrearRepositorio());
        }

        // Crea el boleto con Factory Method, lo persiste y lo agrega a la venta.
        // Devuelve null si ya existe un boleto con ese numero.
        public Boleto Vender(Venta venta, TipoBoleto tipo, int numero, DateTime fechaSalida,
            int tiempoEnDias, double costoEmbarque)
        {
            if (venta == null)
            {
                throw new ArgumentNullException("venta");
            }

            if (repositorio.Buscar(numero) != null)
            {
                return null;
            }

            Boleto boleto = CrearBoleto(tipo, numero, fechaSalida, tiempoEnDias, costoEmbarque);

            if (!repositorio.Agregar(boleto))
            {
                return null;
            }

            venta.Agregar(boleto);
            return boleto;
        }

        public Boleto Buscar(int numeroBoleto)
        {
            return repositorio.Buscar(numeroBoleto);
        }

        public List<Boleto> ListarTodos()
        {
            return repositorio.ListarTodos();
        }

        public List<Boleto> ListarPorTipo(TipoBoleto tipo)
        {
            List<Boleto> resultado = new List<Boleto>();

            foreach (Boleto boleto in repositorio.ListarTodos())
            {
                if (boleto.Tipo == tipo)
                {
                    resultado.Add(boleto);
                }
            }

            return resultado;
        }

        // Modifica los datos de un boleto existente; el numero y el tipo se conservan.
        // Devuelve null si el boleto no existe.
        public Boleto Actualizar(Venta venta, int numero, DateTime fechaSalida, int tiempoEnDias,
            double costoEmbarque)
        {
            Boleto existente = repositorio.Buscar(numero);

            if (existente == null)
            {
                return null;
            }

            Boleto actualizado = CrearBoleto(existente.Tipo, numero, fechaSalida, tiempoEnDias, costoEmbarque);

            if (!repositorio.Actualizar(actualizado))
            {
                return null;
            }

            // Si el boleto pertenece a la venta en curso, tambien se actualiza ahi.
            if (venta != null)
            {
                venta.Actualizar(actualizado);
            }

            return actualizado;
        }

        // Anula un boleto: lo quita del repositorio y de la venta en curso.
        public bool Anular(Venta venta, int numero)
        {
            Boleto existente = repositorio.Buscar(numero);

            if (existente == null || !repositorio.Eliminar(existente))
            {
                return false;
            }

            if (venta != null)
            {
                venta.Eliminar(existente);
            }

            return true;
        }

        private static Boleto CrearBoleto(TipoBoleto tipo, int numero, DateTime fechaSalida,
            int tiempoEnDias, double costoEmbarque)
        {
            CreadorBoleto creador = CreadorBoletoFactory.Crear(tipo);
            return creador.ProcesarBoleto(numero, fechaSalida, tiempoEnDias, costoEmbarque);
        }
    }
}
