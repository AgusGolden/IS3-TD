using Domain;

namespace BLL.Aprobadores
{
    /// <summary>Aprueba préstamos cuyo monto hasta $500.000.</summary>
    public class LiderInmediato : AprobadorPrestamo
    {
        private const decimal MontoMaximo = 500_000m;

        public override string Cargo => "Líder inmediato";

        protected override bool PuedeAprobar(Prestamo prestamo) => prestamo.Monto <= MontoMaximo;
    }
}
