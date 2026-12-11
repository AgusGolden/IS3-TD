using System;

namespace Domain.Iteradores
{
    /// <summary>Recorre la playlist en orden. Falla si la playlist cambia durante el recorrido (fail-fast).</summary>
    internal sealed class IteradorSecuencial : IIterador<Cancion>
    {
        private readonly Playlist _playlist;
        private readonly int _versionInicial;
        private int _posicion;

        public IteradorSecuencial(Playlist playlist)
        {
            _playlist = playlist;
            _versionInicial = playlist.Version;
        }

        public bool HaySiguiente()
        {
            _playlist.VerificarVersion(_versionInicial);
            return _posicion < _playlist.Cantidad;
        }

        public Cancion Siguiente()
        {
            if (!HaySiguiente()) throw new InvalidOperationException("No hay más canciones.");
            return _playlist.En(_posicion++);
        }

        public void Reiniciar() => _posicion = 0;
    }
}
