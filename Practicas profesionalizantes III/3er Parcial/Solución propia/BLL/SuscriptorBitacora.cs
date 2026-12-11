using System.Text.Json;
using Domain;

namespace BLL;

// Escribe de forma serializada (JSON, una línea por evento) los mismos datos que el visual.
public class SuscriptorBitacora : ISuscriptor
{
    private readonly string _ruta;

    public SuscriptorBitacora(string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta)) throw new ArgumentException("Ruta de bitácora inválida.", nameof(ruta));
        _ruta = ruta;
    }

    public void Actualizar(EstadoBateria e)
    {
        try
        {
            var dir = Path.GetDirectoryName(Path.GetFullPath(_ruta));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.AppendAllText(_ruta, JsonSerializer.Serialize(e) + Environment.NewLine);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"[ERROR bitácora] {ex.Message}");
        }
    }
}
