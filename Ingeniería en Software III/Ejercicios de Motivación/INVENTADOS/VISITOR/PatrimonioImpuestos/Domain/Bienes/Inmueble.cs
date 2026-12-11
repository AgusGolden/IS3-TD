namespace Domain.Bienes
{
    public class Inmueble : Bien
    {
        public Inmueble(string descripcion, string partida, decimal valuacionFiscal, bool casaHabitacion) : base(descripcion)
        {
            Partida = partida;
            ValuacionFiscal = valuacionFiscal;
            CasaHabitacion = casaHabitacion;
        }

        public string Partida { get; }
        public decimal ValuacionFiscal { get; }
        public bool CasaHabitacion { get; }

        // Segundo despacho: "this" es Inmueble, así que se llama a Visitar(Inmueble).
        public override void Aceptar(IVisitanteBien visitante) => visitante.Visitar(this);
    }
}
