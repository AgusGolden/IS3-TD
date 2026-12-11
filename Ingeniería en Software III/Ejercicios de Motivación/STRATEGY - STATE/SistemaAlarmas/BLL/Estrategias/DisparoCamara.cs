using Domain;

namespace BLL.Estrategias
{
    /// <summary>Abono Lujo: habilita la cámara para ver qué ocurre en el sitio.</summary>
    public class DisparoCamara : IEstrategiaDisparo
    {
        public Abono Abono => Abono.Lujo;

        public string Disparar(Alarma alarma, Sensor origen)
            => $"Cámara activada apuntando a \"{origen.Ubicacion}\"; transmisión disponible para el cliente.";
    }
}
