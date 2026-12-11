using System.Collections.Generic;

namespace Domain
{
    public interface IHistorialNotificacionesRepository
    {
        void Agregar(RegistroNotificacion registro);
        IReadOnlyList<RegistroNotificacion> ObtenerTodos();
    }
}
