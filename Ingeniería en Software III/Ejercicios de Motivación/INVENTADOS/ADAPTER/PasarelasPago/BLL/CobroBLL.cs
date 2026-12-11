using System;
using System.Collections.Generic;
using System.Linq;
using Domain;
using DAL;
using Services.Pagos;

namespace BLL
{
    /// <summary>
    /// CLIENTE del Adapter: solo conoce IPasarelaPago. No sabe de centavos, códigos numéricos ni XML.
    /// Reglas: las pasarelas se prueban en orden de prioridad, se saltean las que no admiten las cuotas,
    /// y solo se pasa a la siguiente si la falla es del servicio (no si el emisor rechazó la tarjeta).
    /// </summary>
    public class CobroBLL
    {
        private readonly IReadOnlyList<IPasarelaPago> _pasarelas;
        private readonly CobroDAL _dal = new CobroDAL();

        public CobroBLL(IEnumerable<IPasarelaPago> pasarelasPorPrioridad)
        {
            _pasarelas = (pasarelasPorPrioridad ?? throw new ArgumentNullException(nameof(pasarelasPorPrioridad))).ToList();
            if (_pasarelas.Count == 0)
                throw new ArgumentException("Hace falta al menos una pasarela.");
        }

        public Cobro Cobrar(SolicitudCobro solicitud)
        {
            var cobro = new Cobro(_dal.ProximoId(), solicitud, DateTime.Now);
            List<IPasarelaPago> candidatas = _pasarelas.Where(p => p.MaximoCuotas >= solicitud.Cuotas).ToList();

            if (candidatas.Count == 0)
                cobro.RegistrarIntento(ResultadoCobro.Rechazar("-", MotivoRechazo.CuotasNoAdmitidas,
                    $"ninguna pasarela admite {solicitud.Cuotas} cuotas"));

            foreach (IPasarelaPago pasarela in candidatas)
            {
                ResultadoCobro resultado = pasarela.Cobrar(solicitud);
                cobro.RegistrarIntento(resultado);
                if (!resultado.ConvieneReintentarEnOtra)
                    break;   // aprobado, o rechazo del emisor: no se insiste con otra pasarela
            }

            _dal.Insertar(cobro);
            return cobro;
        }

        public IReadOnlyList<Cobro> Historial() => _dal.ObtenerTodos();
    }
}
