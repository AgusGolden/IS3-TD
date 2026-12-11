using System;

namespace DOMAIN
{
    public abstract class Boleto
    {
        public const double CostoBase = 9950;

        private int tiempoEnDias;
        private double costoEmbarque;

        protected Boleto(int numero, DateTime fechaSalida, int tiempoEnDias, double costoEmbarque)
        {
            if (numero <= 0)
            {
                throw new ArgumentOutOfRangeException("numero", "El numero de boleto debe ser mayor a 0.");
            }

            Numero = numero;
            FechaSalida = fechaSalida;
            TiempoEnDias = tiempoEnDias;
            CostoEmbarque = costoEmbarque;
        }

        // El numero identifica al boleto: se asigna una sola vez en el constructor.
        public int Numero { get; private set; }

        public DateTime FechaSalida { get; set; }

        public int TiempoEnDias
        {
            get { return tiempoEnDias; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("TiempoEnDias", "La duracion del viaje debe ser mayor a 0.");
                }

                tiempoEnDias = value;
            }
        }

        public double CostoEmbarque
        {
            get { return costoEmbarque; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("CostoEmbarque", "El costo de embarque no puede ser negativo.");
                }

                costoEmbarque = value;
            }
        }

        public abstract TipoBoleto Tipo { get; }

        public DateTime CalcularRegreso()
        {
            return FechaSalida.AddDays(TiempoEnDias);
        }

        // Precio del boleto: costo base + costo de embarque + adicional de cada categoria.
        public abstract double CostoBoleto();
    }
}
