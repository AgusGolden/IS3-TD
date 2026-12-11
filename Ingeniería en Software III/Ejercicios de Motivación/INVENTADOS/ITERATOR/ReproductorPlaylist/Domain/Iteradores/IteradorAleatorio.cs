using System;

namespace Domain.Iteradores
{
    /// <summary>
    /// Modo aleatorio SIN repetir: baraja los índices (Fisher-Yates) al crearse.
    /// Con la misma semilla, el mismo orden (útil para probar y para "volver a escuchar este shuffle").
    /// </summary>
    internal sealed class IteradorAleatorio : IIterador<Cancion>
    {
        private readonly Playlist _playlist;
        private readonly int _versionInicial;
        private readonly int[] _orden;
        private int _posicion;

        public IteradorAleatorio(Playlist playlist, int semilla)
        {
            _playlist = playlist;
            _versionInicial = playlist.Version;
            _orden = new int[playlist.Cantidad];
            for (int i = 0; i < _orden.Length; i++) _orden[i] = i;

            var random = new Random(semilla);
            for (int i = _orden.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int tmp = _orden[i];
                _orden[i] = _orden[j];
                _orden[j] = tmp;
            }
        }

        public bool HaySiguiente()
        {
            _playlist.VerificarVersion(_versionInicial);
            return _posicion < _orden.Length;
        }

        public Cancion Siguiente()
        {
            if (!HaySiguiente()) throw new InvalidOperationException("No hay más canciones.");
            return _playlist.En(_orden[_posicion++]);
        }

        public void Reiniciar() => _posicion = 0;   // mismo orden barajado
    }
}
