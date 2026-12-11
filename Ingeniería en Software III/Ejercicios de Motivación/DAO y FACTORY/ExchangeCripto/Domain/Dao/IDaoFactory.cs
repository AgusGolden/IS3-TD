namespace Domain.Dao
{
    /// <summary>
    /// Factory de DAOs. Cada implementación (Memoria, SQL Server, ...) entrega una
    /// FAMILIA de DAOs coherente entre sí. La BLL solo conoce esta interfaz.
    /// </summary>
    public interface IDaoFactory
    {
        ICuentaDao CrearCuentaDao();
        IOperacionDao CrearOperacionDao();
    }
}
