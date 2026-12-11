using DAL.Implementation.SQL_Server;
using DAL;
using Domain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Logic
{
    public class BoletoLogic
    {
        public BoletoLogic()
        {

        }

        // CRUD para la lista de boletos vendidos.

        public void Actualizar(object[] fila)
        {
            try
            {
                BoletoRepository _boletoRepository = new BoletoRepository();
                _boletoRepository.Update(fila);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar boleto: " + ex.Message);
            }
        }

        public bool Agregar(Boleto unBoleto, TipoBoletoEnum tipo)
        {
            try
            {
                BoletoRepository _boletoRepository = new BoletoRepository();
                _boletoRepository.Add(unBoleto, tipo);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al agregar boleto: " + ex.Message);
                return false;
            }
        }

        public DataTable Buscar(int numero)
        {
            try
            {
                BoletoRepository _boletoRepository = new BoletoRepository();
                DataTable tabla = _boletoRepository.GetById(numero);
                return tabla;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al buscar boleto: " + ex.Message);
                return null;
            }
        }
        
        public void Eliminar(object[] fila)
        {
            try
            {
                BoletoRepository _boletoRepository = new BoletoRepository();
                _boletoRepository.Delete(fila);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar boletos: " + ex.Message);
            }
        }
        
        public DataTable ListarTodos()
        {
            try
            {
                BoletoRepository _boletoRepository = new BoletoRepository();
                DataTable TablaBoletos = _boletoRepository.GetAll();
                return TablaBoletos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al listar: " + ex.Message);
                return null;
            }
        }
    
        public int ObtenerNuevoNumeroBoleto()
        {
            BoletoRepository _boletoRepository = new BoletoRepository();
            try
            {
                return _boletoRepository.ObtenerNuevoNumeroBoleto();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al listar: " + ex.Message);
                return _boletoRepository.ObtenerNuevoNumeroBoleto();
            }
        }
    }
}
