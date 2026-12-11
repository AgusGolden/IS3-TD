using PruebasPatrones.P04_Builder.Domain;

namespace PruebasPatrones.P04_Builder.BLL
{
    public class P04_Builder_PcOficinaBuilder : P04_Builder_IComputadoraBuilder
    {
        private P04_Builder_Computadora _pc = new P04_Builder_Computadora();
    
        public void Reiniciar() { _pc = new P04_Builder_Computadora { Tipo = "PC Oficina" }; }
        public void InstalarProcesador() { _pc.Procesador = "Intel Core i3"; }
        public void InstalarRam() { _pc.RamGb = 8; }
        public void InstalarAlmacenamiento() { _pc.Almacenamiento = "SSD 512GB"; }
        public void InstalarPlacaVideo() { _pc.PlacaVideo = null; } // Paso opcional
        public P04_Builder_Computadora ObtenerResultado() { return _pc; }
    }
}
