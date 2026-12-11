namespace Domain
{
    /// <summary>
    /// Observer: quien quiere enterarse de que un sensor detectó algo.
    /// Es la flecha Sensor -> Alarma del diagrama del enunciado.
    /// </summary>
    public interface IObservadorSensor
    {
        void Disparar(Sensor origen);
    }
}
