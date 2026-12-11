using Domain;

namespace BLL.Builders
{
    /// <summary>BUILDER CONCRETO 1: produce la computadora (el objeto armado).</summary>
    public class ComputadoraBuilder : EquipoBuilderBase
    {
        public Computadora Construir()
        {
            Validar();
            var pc = new Computadora(Nombre, Procesador, PlacaMadre, Memorias, Discos, PlacaVideo, Fuente, Gabinete);
            Reiniciar(null);   // el builder queda listo para el próximo equipo
            return pc;
        }
    }
}
