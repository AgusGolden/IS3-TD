using System;
using System.Collections.Generic;
using BLL.Historial;
using Domain;

namespace BLL
{
    /// <summary>
    /// Reglas del combate 1 vs 1:
    /// - Antes de recibir un golpe, se guarda el estado del defensor (memento).
    /// - Recibir un golpe corta la racha del defensor.
    /// - Al dar 5 golpes seguidos, el atacante recupera su salud anterior.
    /// Qué tan atrás puede volver depende del historial elegido (V1 o V2).
    /// </summary>
    public class Pelea
    {
        public const int GolpesParaRecuperar = 5;

        private readonly Dictionary<Personaje, Rincon> _rincones = new Dictionary<Personaje, Rincon>();

        public Pelea(Personaje jugador1, Personaje jugador2, Func<IHistorialEstados> crearHistorial)
        {
            if (jugador1 == null) throw new ArgumentNullException(nameof(jugador1));
            if (jugador2 == null) throw new ArgumentNullException(nameof(jugador2));
            if (ReferenceEquals(jugador1, jugador2)) throw new ArgumentException("Un personaje no puede pelear contra sí mismo.");
            if (crearHistorial == null) throw new ArgumentNullException(nameof(crearHistorial));

            Jugador1 = jugador1;
            Jugador2 = jugador2;
            _rincones[jugador1] = new Rincon(crearHistorial());
            _rincones[jugador2] = new Rincon(crearHistorial());
        }

        public Personaje Jugador1 { get; }
        public Personaje Jugador2 { get; }

        public bool Terminada => Jugador1.EstaDerrotado || Jugador2.EstaDerrotado;

        public ResultadoGolpe Golpear(Personaje atacante, TipoGolpe golpe)
        {
            if (atacante == null || !_rincones.ContainsKey(atacante))
                throw new ArgumentException("El atacante no participa de esta pelea.", nameof(atacante));
            if (Terminada)
                throw new InvalidOperationException("La pelea ya terminó.");

            Personaje defensor = ReferenceEquals(atacante, Jugador1) ? Jugador2 : Jugador1;
            Rincon rinconAtacante = _rincones[atacante];
            Rincon rinconDefensor = _rincones[defensor];

            rinconDefensor.Historial.Guardar(defensor.GuardarEstado());
            int danio = defensor.RecibirGolpe(golpe);
            rinconDefensor.GolpesSeguidos = 0;

            rinconAtacante.GolpesSeguidos++;
            int racha = rinconAtacante.GolpesSeguidos;
            int? saludRecuperada = null;

            if (rinconAtacante.GolpesSeguidos == GolpesParaRecuperar)
            {
                rinconAtacante.GolpesSeguidos = 0;
                if (rinconAtacante.Historial.HayEstadoGuardado)
                {
                    atacante.Restaurar(rinconAtacante.Historial.Recuperar());
                    saludRecuperada = atacante.Salud;
                }
            }

            return new ResultadoGolpe(atacante.Nombre, defensor.Nombre, golpe, danio,
                                      defensor.Salud, racha, saludRecuperada);
        }

        /// <summary>Estado de cada jugador dentro de la pelea (no es del personaje en sí).</summary>
        private sealed class Rincon
        {
            public Rincon(IHistorialEstados historial)
            {
                Historial = historial ?? throw new ArgumentNullException(nameof(historial));
            }

            public IHistorialEstados Historial { get; }
            public int GolpesSeguidos { get; set; }
        }
    }
}
