using Domain;

namespace BLL
{
    /// <summary>Lo que pasó en un golpe, para que la UI lo muestre sin calcular nada.</summary>
    public class ResultadoGolpe
    {
        public ResultadoGolpe(string atacante, string defensor, TipoGolpe golpe, int danio,
                              int saludDefensor, int golpesSeguidos, int? saludRecuperada)
        {
            Atacante = atacante;
            Defensor = defensor;
            Golpe = golpe;
            Danio = danio;
            SaludDefensor = saludDefensor;
            GolpesSeguidos = golpesSeguidos;
            SaludRecuperada = saludRecuperada;
        }

        public string Atacante { get; }
        public string Defensor { get; }
        public TipoGolpe Golpe { get; }
        public int Danio { get; }
        public int SaludDefensor { get; }
        public int GolpesSeguidos { get; }

        /// <summary>Si el golpe completó la racha y el atacante recuperó salud, su nueva salud.</summary>
        public int? SaludRecuperada { get; }
    }
}
