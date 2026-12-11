using PruebasPatrones.P04_Builder.Domain;

namespace PruebasPatrones.P04_Builder.BLL
{
    public interface P04_Builder_IComputadoraBuilder
    {
        void Reiniciar();
        void InstalarProcesador();
        void InstalarRam();
        void InstalarAlmacenamiento();
        void InstalarPlacaVideo();
        P04_Builder_Computadora ObtenerResultado();
    }
}
