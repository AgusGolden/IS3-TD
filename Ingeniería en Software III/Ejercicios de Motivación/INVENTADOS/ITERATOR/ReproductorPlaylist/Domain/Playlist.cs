using System;
using System.Collections;
using System.Collections.Generic;
using Domain.Iteradores;

namespace Domain
{
    /// <summary>
    /// CONCRETE AGGREGATE. Guarda las canciones en un arreglo PRIVADO: nadie de afuera conoce
    /// la estructura, solo la recorre con iteradores.
    /// Además implementa IEnumerable para poder usar foreach (el iterador "a la .NET", con yield).
    /// </summary>
    public class Playlist : IColeccionIterable<Cancion>, IEnumerable<Cancion>
    {
        private Cancion[] _canciones = new Cancion[4];

        public Playlist(string nombre)
        {
            Nombre = nombre;
        }

        public string Nombre { get; }
        public int Cantidad { get; private set; }

        /// <summary>Cambia con cada modificación: los iteradores la usan para detectar cambios durante el recorrido.</summary>
        internal int Version { get; private set; }

        public void Agregar(Cancion cancion)
        {
            if (cancion == null) throw new ArgumentNullException(nameof(cancion));
            for (int i = 0; i < Cantidad; i++)
                if (_canciones[i].Id == cancion.Id)
                    throw new InvalidOperationException($"'{cancion.Titulo}' ya está en {Nombre}.");
            if (Cantidad == _canciones.Length)
                Array.Resize(ref _canciones, _canciones.Length * 2);
            _canciones[Cantidad++] = cancion;
            Version++;
        }

        public void Quitar(int idCancion)
        {
            for (int i = 0; i < Cantidad; i++)
            {
                if (_canciones[i].Id != idCancion) continue;
                Array.Copy(_canciones, i + 1, _canciones, i, Cantidad - i - 1);
                _canciones[--Cantidad] = null;
                Version++;
                return;
            }
            throw new InvalidOperationException($"La canción {idCancion} no está en {Nombre}.");
        }

        public IIterador<Cancion> CrearIterador() => new IteradorSecuencial(this);

        public IIterador<Cancion> CrearIterador(ModoReproduccion modo, int semilla = 0)
            => modo == ModoReproduccion.Aleatorio ? (IIterador<Cancion>)new IteradorAleatorio(this, semilla) : new IteradorSecuencial(this);

        public IEnumerator<Cancion> GetEnumerator()
        {
            int version = Version;
            for (int i = 0; i < Cantidad; i++)
            {
                VerificarVersion(version);
                yield return _canciones[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        internal Cancion En(int indice) => _canciones[indice];

        internal void VerificarVersion(int esperada)
        {
            if (Version != esperada)
                throw new InvalidOperationException($"La playlist '{Nombre}' se modificó durante el recorrido.");
        }
    }
}
