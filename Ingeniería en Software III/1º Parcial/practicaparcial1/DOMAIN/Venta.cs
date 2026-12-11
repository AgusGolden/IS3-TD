using System;
using System.Collections.Generic;

namespace DOMAIN
{
    public class Venta
    {
        public DateTime FechaVenta { get; set; }

        private readonly List<Boleto> boletosVendidos = new List<Boleto>();

        public Venta()
        {
            FechaVenta = DateTime.Now;
        }

        public double Total
        {
            get
            {
                double total = 0;

                foreach (Boleto boleto in boletosVendidos)
                {
                    total += boleto.CostoBoleto();
                }

                return total;
            }
        }

        public bool Actualizar(Boleto unBoleto)
        {
            if (unBoleto == null)
            {
                return false;
            }

            Boleto boletoExistente = Buscar(unBoleto.Numero);

            if (boletoExistente == null)
            {
                return false;
            }

            int indice = boletosVendidos.IndexOf(boletoExistente);
            boletosVendidos[indice] = unBoleto;

            return true;
        }

        public bool Agregar(Boleto unBoleto)
        {
            if (unBoleto == null)
            {
                return false;
            }

            if (Buscar(unBoleto.Numero) != null)
            {
                return false;
            }

            boletosVendidos.Add(unBoleto);
            return true;
        }

        public Boleto Buscar(int numeroBoleto)
        {
            foreach (Boleto boleto in boletosVendidos)
            {
                if (boleto.Numero == numeroBoleto)
                {
                    return boleto;
                }
            }

            return null;
        }

        public bool Eliminar(Boleto unBoleto)
        {
            if (unBoleto == null)
            {
                return false;
            }

            Boleto boletoExistente = Buscar(unBoleto.Numero);

            if (boletoExistente == null)
            {
                return false;
            }

            return boletosVendidos.Remove(boletoExistente);
        }

        public List<Boleto> ListarTodos()
        {
            return new List<Boleto>(boletosVendidos);
        }
    }
}
