using Domain;

namespace BLL.Aprobadores
{
    /// <summary>Aprueba préstamos cuyo monto no supera los $100.000.</summary>
    public class EjecutivoCuenta : AprobadorPrestamo
    {
        private const decimal MontoMaximo = 100_000m;

        public override string Cargo => "Ejecutivo de cuenta";

        protected override bool PuedeAprobar(Prestamo prestamo) => prestamo.Monto <= MontoMaximo;
    }
}
