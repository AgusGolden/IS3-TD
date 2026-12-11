namespace Services
{
    /// <summary>Numeración de comprobantes con prefijo del ciclo lectivo.</summary>
    public class GeneradorComprobantes
    {
        private readonly string _prefijo;
        private int _ultimo;

        public GeneradorComprobantes(int cicloLectivo)
        {
            _prefijo = $"INS-{cicloLectivo}-";
        }

        public string Siguiente() => _prefijo + (++_ultimo).ToString("00000");
    }
}
