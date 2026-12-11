using Domain;

namespace BLL.Estrategias
{
    /// <summary>Abono Básico: hace sonar la bocina.</summary>
    public class DisparoBocina : IEstrategiaDisparo
    {
        public Abono Abono => Abono.Basico;

        public string Disparar(Alarma alarma, Sensor origen)
            => $"Bocina sonando (timbre {alarma.Timbre}, {alarma.Frecuencia} Hz).";
    }
}
