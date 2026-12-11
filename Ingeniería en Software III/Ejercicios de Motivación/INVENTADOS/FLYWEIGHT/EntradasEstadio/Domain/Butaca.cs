namespace Domain
{
    /// <summary>
    /// CONTEXTO: lo único propio de cada butaca (fila, número, estado) y una REFERENCIA
    /// al flyweight compartido. Pesa unos pocos bytes en lugar de varios KB.
    /// </summary>
    public sealed class Butaca
    {
        public Butaca(TipoSector sector, int fila, int numero)
        {
            Sector = sector;
            Fila = fila;
            Numero = numero;
        }

        public TipoSector Sector { get; }
        public int Fila { get; }
        public int Numero { get; }
        public bool Vendida { get; private set; }

        public void Vender()
        {
            if (Vendida)
                throw new System.InvalidOperationException($"La butaca {this} ya está vendida.");
            Vendida = true;
        }

        public decimal Precio(Evento evento) => Sector.Precio(Fila, evento);

        public override string ToString() => $"{Sector.Nombre} F{Fila} N{Numero}";
    }
}
