using System.Collections.Generic;

namespace UI.Comparacion
{
    /// <summary>
    /// SOLO PARA COMPARAR: así sería la butaca sin Flyweight. Cada una carga su propia copia
    /// del nombre, los beneficios y el plano del sector.
    /// </summary>
    internal sealed class ButacaSinFlyweight
    {
        public ButacaSinFlyweight(string sector, decimal precioBase, bool techado, List<string> beneficios, byte[] plano, int fila, int numero)
        {
            Sector = sector;
            PrecioBase = precioBase;
            Techado = techado;
            Beneficios = beneficios;
            Plano = plano;
            Fila = fila;
            Numero = numero;
        }

        public string Sector { get; }
        public decimal PrecioBase { get; }
        public bool Techado { get; }
        public List<string> Beneficios { get; }
        public byte[] Plano { get; }
        public int Fila { get; }
        public int Numero { get; }
    }
}
