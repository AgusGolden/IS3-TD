using PruebasPatrones.P04_Builder.Domain;

namespace PruebasPatrones.P04_Builder.BLL
{
    public class P04_Builder_DirectorArmado
    {
        public P04_Builder_Computadora ConstruirEquipoCompleto(P04_Builder_IComputadoraBuilder builder)
        {
            builder.Reiniciar();
            builder.InstalarProcesador();
            builder.InstalarRam();
            builder.InstalarAlmacenamiento();
            builder.InstalarPlacaVideo();
            return builder.ObtenerResultado();
        }
    }
}
