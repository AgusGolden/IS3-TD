namespace Domain;

// Subject del patrón Observer. Relación 1 a * con los suscriptores.
public class Bateria
{
    private const int MinutosPorPorcientoCarga = 1;
    private const int MinutosPorPorcientoUso = 2;
    private readonly List<ISuscriptor> _suscriptores = new();
    private bool _conectado;
    private int _carga;

    public Bateria(int cargaInicial = 0)
    {
        ValidarCarga(cargaInicial);
        _carga = cargaInicial;
    }

    public int Carga => _carga;

    // Minutos restantes de carga (0 si está completa).
    public int TiempoCarga => (100 - _carga) * MinutosPorPorcientoCarga;

    // Minutos restantes de uso (solo si está desconectada de la tensión).
    public int TiempoUso => _conectado ? 0 : _carga * MinutosPorPorcientoUso;

    public bool Conectado
    {
        get => _conectado;
        set
        {
            if (_conectado == value) return;
            _conectado = value;
            Notificar(); // se notifica cada vez que Conectado se modifica
        }
    }

    public void ModificarCarga(int carga)
    {
        ValidarCarga(carga);
        _carga = carga;
    }

    public void Suscribir(ISuscriptor s)
    {
        if (s == null) throw new ArgumentNullException(nameof(s));
        if (!_suscriptores.Contains(s)) _suscriptores.Add(s);
    }

    public void Desuscribir(ISuscriptor s) => _suscriptores.Remove(s);

    public EstadoBateria ObtenerEstado() => new(DateTime.Now, _conectado, _carga, TiempoCarga, TiempoUso);

    public void Notificar()
    {
        var estado = ObtenerEstado();
        foreach (var s in _suscriptores.ToList()) s.Actualizar(estado);
    }

    private static void ValidarCarga(int carga)
    {
        if (carga < 0 || carga > 100)
            throw new ArgumentOutOfRangeException(nameof(carga), "La carga debe estar entre 0 y 100.");
    }
}
