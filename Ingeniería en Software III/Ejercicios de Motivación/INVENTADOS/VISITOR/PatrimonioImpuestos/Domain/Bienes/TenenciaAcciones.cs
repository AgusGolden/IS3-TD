namespace Domain.Bienes
{
    public class TenenciaAcciones : Bien
    {
        public TenenciaAcciones(string descripcion, string especie, int cantidad, decimal cotizacion, Moneda moneda, bool emisorArgentino)
            : base(descripcion)
        {
            Especie = especie;
            Cantidad = cantidad;
            Cotizacion = cotizacion;
            Moneda = moneda;
            EmisorArgentino = emisorArgentino;
        }

        public string Especie { get; }
        public int Cantidad { get; }
        public decimal Cotizacion { get; }
        public Moneda Moneda { get; }
        public bool EmisorArgentino { get; }

        public override void Aceptar(IVisitanteBien visitante) => visitante.Visitar(this);
    }
}
