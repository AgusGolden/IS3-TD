using PruebasPatrones.P04_Builder.Domain;

namespace PruebasPatrones.P04_Builder.BLL
{
    public class P04_Builder_PcGamerBuilder : P04_Builder_IComputadoraBuilder
    {
        private P04_Builder_Computadora _pc = new P04_Builder_Computadora();
    
        public void Reiniciar() { _pc = new P04_Builder_Computadora { Tipo = "PC Gamer" }; }
        public void InstalarProcesador() { _pc.Procesador = "Ryzen 7 7800X3D"; }
        public void InstalarRam() { _pc.RamGb = 32; }
        public void InstalarAlmacenamiento() { _pc.Almacenamiento = "NVMe 2TB"; }
        public void InstalarPlacaVideo() { _pc.PlacaVideo = "RTX 4070"; }
        public P04_Builder_Computadora ObtenerResultado() { return _pc; }
    }
}
