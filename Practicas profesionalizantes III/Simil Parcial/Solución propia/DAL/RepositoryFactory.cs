namespace DAL;

public enum TipoRepositorio { Memory }

// Factory: la BLL no conoce la implementación concreta (hoy Memory, mañana SqlServer).
public static class RepositoryFactory
{
    public static IRepository Crear(TipoRepositorio tipo) => tipo switch
    {
        TipoRepositorio.Memory => new MemoryRepository(),
        _ => throw new NotSupportedException($"Repositorio {tipo} no soportado.")
    };
}
