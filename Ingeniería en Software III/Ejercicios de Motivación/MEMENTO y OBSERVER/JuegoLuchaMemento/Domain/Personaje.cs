using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Domain
{
    /// <summary>
    /// Originator del Memento: sabe guardar su estado en un memento y restaurarlo,
    /// sin que nadie de afuera pueda tocar la salud directamente.
    /// </summary>
    public class Personaje
    {
        public const int SaludMaxima = 100;

        public Personaje(string nombre, int velocidad, IDictionary<string, string> caracteristicas = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
            if (velocidad < 1 || velocidad > 10)
                throw new ArgumentOutOfRangeException(nameof(velocidad), "La velocidad va de 1 a 10.");

            Nombre = nombre;
            Velocidad = velocidad;
            Caracteristicas = new ReadOnlyDictionary<string, string>(
                new Dictionary<string, string>(caracteristicas ?? new Dictionary<string, string>()));
            Salud = SaludMaxima;
        }

        public string Nombre { get; }
        public int Velocidad { get; }

        /// <summary>Atributos propios de cada luchador (estilo, arma, etc.).</summary>
        public IReadOnlyDictionary<string, string> Caracteristicas { get; }

        public int Salud { get; private set; }

        public bool EstaDerrotado => Salud == 0;

        /// <summary>Aplica el daño del golpe y devuelve cuánto quitó.</summary>
        public int RecibirGolpe(TipoGolpe golpe)
        {
            if (EstaDerrotado)
                throw new InvalidOperationException($"{Nombre} ya fue derrotado.");

            int danio = DanioDe(golpe);
            Salud = Math.Max(0, Salud - danio);
            return danio;
        }

        public IMementoPersonaje GuardarEstado() => new Memento(this, Salud);

        public void Restaurar(IMementoPersonaje memento)
        {
            var propio = memento as Memento;
            if (propio == null || !ReferenceEquals(propio.Origen, this))
                throw new ArgumentException($"El memento no pertenece a {Nombre}.", nameof(memento));

            Salud = propio.Salud;
        }

        private static int DanioDe(TipoGolpe golpe)
        {
            switch (golpe)
            {
                case TipoGolpe.Debil: return 5;
                case TipoGolpe.Intermedio: return 10;
                case TipoGolpe.Fuerte: return 20;
                default: throw new ArgumentOutOfRangeException(nameof(golpe), golpe, "Golpe desconocido.");
            }
        }

        /// <summary>
        /// Memento concreto. Es privado y anidado: solo Personaje puede crearlo y leer su estado.
        /// Afuera circula como IMementoPersonaje.
        /// </summary>
        private sealed class Memento : IMementoPersonaje
        {
            public Memento(Personaje origen, int salud)
            {
                Origen = origen;
                Salud = salud;
                Fecha = DateTime.Now;
            }

            public Personaje Origen { get; }
            public int Salud { get; }
            public DateTime Fecha { get; }
        }
    }
}
