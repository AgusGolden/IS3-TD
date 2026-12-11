namespace Domain.Iteradores
{
    /// <summary>ITERATOR (la interfaz GoF, explícita para verla; en .NET el equivalente es IEnumerator&lt;T&gt;).</summary>
    public interface IIterador<out T>
    {
        bool HaySiguiente();
        T Siguiente();
        void Reiniciar();
    }

    /// <summary>AGGREGATE: una colección que sabe crear iteradores sobre sí misma.</summary>
    public interface IColeccionIterable<out T>
    {
        IIterador<T> CrearIterador();
    }
}
