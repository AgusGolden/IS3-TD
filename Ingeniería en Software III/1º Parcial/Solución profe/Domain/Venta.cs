using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Venta
    {
        private List<Boleto> _boletosVendidos = new List<Boleto>();

        public Venta()
        {
            Id = Guid.NewGuid();
            FechaVenta = DateTime.Now;
        }

        public Venta(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
        public List<Boleto> Boletos { get { return this._boletosVendidos; } }
        public DateTime FechaVenta { get; set; }
        public double PrecioTotal { 
            get
            {
                double precio = 0;
                foreach(Boleto boleto in  _boletosVendidos)
                {
                    precio += boleto.CostoBoleto();
                }
                return precio;
            }
        }

        public bool Actualizar(Boleto unBoleto)
        {
            var boletoExistente = this._boletosVendidos.Find(boleto => boleto.Numero.Equals(unBoleto.Numero));
            if (boletoExistente != null)
            {
                boletoExistente.FechaSalida = unBoleto.FechaSalida;
                boletoExistente.Destino = unBoleto.Destino;

                return true;
            }
            return false;
        }

        public bool Agregar(Boleto unBoleto) 
        {
            this._boletosVendidos.Add(unBoleto); 
            return true;
        }

        public Boleto Buscar(int numeroBoleto)
        {
            return this._boletosVendidos.Find(boleto => boleto.Numero.Equals(numeroBoleto));
        }

        public bool Eliminar(Boleto unBoleto)
        {
            this._boletosVendidos.Remove(unBoleto);
            return true;
        }

        public List<Boleto> ListarTodos() 
        {
            return _boletosVendidos;
        }
    }
}
