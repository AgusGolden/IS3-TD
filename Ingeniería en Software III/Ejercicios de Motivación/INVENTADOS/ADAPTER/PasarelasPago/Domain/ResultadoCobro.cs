namespace Domain
{
    public class ResultadoCobro
    {
        private ResultadoCobro(string pasarela, bool aprobado, string autorizacion, MotivoRechazo motivo, string detalle)
        {
            Pasarela = pasarela;
            Aprobado = aprobado;
            Autorizacion = autorizacion;
            Motivo = motivo;
            Detalle = detalle;
        }

        public string Pasarela { get; }
        public bool Aprobado { get; }
        public string Autorizacion { get; }
        public MotivoRechazo Motivo { get; }
        public string Detalle { get; }

        /// <summary>Si el rechazo es de la tarjeta, probar con otra pasarela no tiene sentido.</summary>
        public bool ConvieneReintentarEnOtra =>
            !Aprobado && (Motivo == MotivoRechazo.ServicioNoDisponible || Motivo == MotivoRechazo.CuotasNoAdmitidas);

        public static ResultadoCobro Aprobar(string pasarela, string autorizacion)
            => new ResultadoCobro(pasarela, true, autorizacion, MotivoRechazo.Ninguno, null);

        public static ResultadoCobro Rechazar(string pasarela, MotivoRechazo motivo, string detalle)
            => new ResultadoCobro(pasarela, false, null, motivo, detalle);
    }
}
