using System;
using System.Collections.Generic;
using Domain;
using Domain.Iteradores;

namespace BLL
{
    /// <summary>
    /// CLIENTE del Iterator: reproduce desde CUALQUIER iterador (playlist en orden, aleatoria,
    /// filtrada, repetida o el catálogo paginado) sin saber de qué colección viene.
    /// Regla: una sesión de reproducción dura como máximo el tiempo indicado.
    /// </summary>
    public class ReproductorBLL
    {
        public IReadOnlyList<Cancion> Reproducir(IIterador<Cancion> iterador, int maximoCanciones, TimeSpan? tiempoMaximo = null)
        {
            if (iterador == null) throw new ArgumentNullException(nameof(iterador));
            var reproducidas = new List<Cancion>();
            int segundos = 0;

            while (reproducidas.Count < maximoCanciones && iterador.HaySiguiente())
            {
                Cancion c = iterador.Siguiente();
                if (tiempoMaximo.HasValue && segundos + c.DuracionSegundos > tiempoMaximo.Value.TotalSeconds)
                    break;
                segundos += c.DuracionSegundos;
                reproducidas.Add(c);
            }
            return reproducidas;
        }
    }
}
