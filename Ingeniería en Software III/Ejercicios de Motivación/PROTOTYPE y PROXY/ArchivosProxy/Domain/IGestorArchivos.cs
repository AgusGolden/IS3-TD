namespace Domain
{
    /// <summary>
    /// Subject del Proxy: la interfaz común al objeto real y al proxy.
    /// El cliente trabaja contra esto y no sabe cuál de los dos tiene.
    /// </summary>
    public interface IGestorArchivos
    {
        string Leer(string nombreArchivo);
        void Escribir(string nombreArchivo, string contenido);
        void Eliminar(string nombreArchivo);
    }
}
