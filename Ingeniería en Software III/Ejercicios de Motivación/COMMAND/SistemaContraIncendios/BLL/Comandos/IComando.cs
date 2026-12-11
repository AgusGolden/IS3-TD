namespace BLL.Comandos
{
    /// <summary>Una acción del sistema encapsulada como objeto: se puede asignar, guardar y deshacer.</summary>
    public interface IComando
    {
        string Descripcion { get; }
        void Ejecutar();
        void Deshacer();
    }
}
