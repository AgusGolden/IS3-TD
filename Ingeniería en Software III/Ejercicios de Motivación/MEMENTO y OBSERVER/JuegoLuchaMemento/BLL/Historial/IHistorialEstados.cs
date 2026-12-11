using Domain;

namespace BLL.Historial
{
    /// <summary>
    /// Caretaker: guarda mementos sin mirar adentro. Hay dos versiones,
    /// una por cada versión del enunciado.
    /// </summary>
    public interface IHistorialEstados
    {
        bool HayEstadoGuardado { get; }
        void Guardar(IMementoPersonaje memento);
        IMementoPersonaje Recuperar();
    }
}
