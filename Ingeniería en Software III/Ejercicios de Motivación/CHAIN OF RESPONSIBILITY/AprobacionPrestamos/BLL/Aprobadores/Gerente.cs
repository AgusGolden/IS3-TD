using Domain;

namespace BLL.Aprobadores
{
    /// <summary>Aprueba préstamos cuyo monto hasta $1.000.000.</summary>
    public class Gerente : AprobadorPrestamo
    {
        private const decimal MontoMaximo = 1_000_000m;

        public override string Cargo => "Gerente";

        protected override bool PuedeAprobar(Prestamo prestamo) => prestamo.Monto <= MontoMaximo;
    }
}
