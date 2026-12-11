namespace Domain
{
    /// <summary>Cómo está guardado un sector en la base: datos del flyweight y cuántas butacas tiene.</summary>
    public class DefinicionSector
    {
        public DefinicionSector(string nombre, decimal precioBase, bool techado, string[] beneficios, int filas, int butacasPorFila)
        {
            Nombre = nombre;
            PrecioBase = precioBase;
            Techado = techado;
            Beneficios = beneficios;
            Filas = filas;
            ButacasPorFila = butacasPorFila;
        }

        public string Nombre { get; }
        public decimal PrecioBase { get; }
        public bool Techado { get; }
        public string[] Beneficios { get; }
        public int Filas { get; }
        public int ButacasPorFila { get; }
    }
}
