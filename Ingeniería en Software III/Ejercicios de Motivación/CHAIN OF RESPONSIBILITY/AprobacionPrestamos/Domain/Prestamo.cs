using System;

namespace Domain
{
    /// <summary>
    /// Préstamo solicitado por un cliente. El estado de aprobación solo cambia
    /// a través de Aprobar(), nunca desde afuera con un setter público.
    /// </summary>
    public class Prestamo
    {
        public Prestamo(Cliente cliente, decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentOutOfRangeException(nameof(monto), "El monto debe ser mayor a 0.");

            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            Monto = monto;
        }

        public Cliente Cliente { get; }
        public decimal Monto { get; }
        public bool Aprobado { get; private set; }
        public string AprobadoPor { get; private set; }

        public void Aprobar(string aprobador)
        {
            if (string.IsNullOrWhiteSpace(aprobador))
                throw new ArgumentException("Hay que indicar quién aprueba.", nameof(aprobador));
            if (Aprobado)
                throw new InvalidOperationException($"El préstamo ya fue aprobado por {AprobadoPor}.");

            Aprobado = true;
            AprobadoPor = aprobador;
        }
    }
}
