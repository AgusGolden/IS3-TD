namespace Domain
{
    /// <summary>
    /// Strategy: el algoritmo de disparo. La Alarma depende de esta interfaz,
    /// no de una implementación concreta, así que el algoritmo se elige por instancia.
    /// Las implementaciones viven en la BLL.
    /// </summary>
    public interface IEstrategiaDisparo
    {
        Abono Abono { get; }

        /// <summary>Ejecuta la reacción y devuelve una descripción de lo que hizo.</summary>
        string Disparar(Alarma alarma, Sensor origen);
    }
}
