namespace Domain
{
    /// <summary>Resultado de leer una línea (o bloque) del archivo: un movimiento o el motivo del error.</summary>
    public class RegistroLeido
    {
        private RegistroLeido(int linea, Movimiento movimiento, string error)
        {
            Linea = linea;
            Movimiento = movimiento;
            Error = error;
        }

        public int Linea { get; }
        public Movimiento Movimiento { get; }
        public string Error { get; }
        public bool EsValido => Movimiento != null;

        public static RegistroLeido Ok(int linea, Movimiento movimiento) => new RegistroLeido(linea, movimiento, null);
        public static RegistroLeido ConError(int linea, string error) => new RegistroLeido(linea, null, error);
    }
}
