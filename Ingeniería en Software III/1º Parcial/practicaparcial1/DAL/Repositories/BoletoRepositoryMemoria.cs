using DOMAIN;
using DOMAIN.Repositories;
using System.Collections.Generic;

namespace DAL.Repositories
{
    public class BoletoRepositoryMemoria : IBoletoRepository
    {
        private readonly List<Boleto> boletos = new List<Boleto>();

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

            int indice = boletos.IndexOf(boletoExistente);
            boletos[indice] = unBoleto;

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

            boletos.Add(unBoleto);
            return true;
        }

        public Boleto Buscar(int numeroBoleto)
        {
            foreach (Boleto boleto in boletos)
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

            return boletos.Remove(boletoExistente);
        }

        public List<Boleto> ListarTodos()
        {
            return new List<Boleto>(boletos);
        }
    }
}
