using Domain;

namespace BLL.Aprobadores
{
    /// <summary>Último eslabón: aprueba cualquier monto (en la práctica, los mayores a $1.000.000).</summary>
    public class Director : AprobadorPrestamo
    {
        public override string Cargo => "Director";

        protected override bool PuedeAprobar(Prestamo prestamo) => true;
    }
}
