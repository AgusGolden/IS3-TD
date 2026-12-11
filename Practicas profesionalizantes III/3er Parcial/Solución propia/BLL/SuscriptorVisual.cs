using Domain;

namespace BLL;

public class SuscriptorVisual : ISuscriptor
{
    public void Actualizar(EstadoBateria e)
    {
        Console.WriteLine(Formatear(e));
    }

    public static string Formatear(EstadoBateria e)
    {
        var estado = e.Conectado ? "Cargando (conectada)" : "Desconectada (en uso)";
        var detalle = e.Conectado
            ? (e.Carga < 100 ? $"Tiempo restante para carga completa: {e.TiempoCarga} min" : "Carga completa")
            : $"Tiempo estimado de uso: {e.TiempoUso} min";
        return $"[VISUAL] Estado: {estado} | Carga: {e.Carga}% | {detalle}";
    }
}
