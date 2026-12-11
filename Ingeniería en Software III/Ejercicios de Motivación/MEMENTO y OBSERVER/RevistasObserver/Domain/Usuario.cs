using System;
using System.Collections.Generic;

namespace Domain
{
    /// <summary>
    /// Usuario de la app móvil. Es un observador: cada noticia que le llega
    /// queda en su bandeja de notificaciones (lo que vería en el celular).
    /// </summary>
    public class Usuario : IObservadorNoticias
    {
        private readonly List<Noticia> _bandeja = new List<Noticia>();

        public Usuario(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
            Nombre = nombre;
        }

        public string Nombre { get; }

        public IReadOnlyList<Noticia> Bandeja => _bandeja;

        public void Notificar(Noticia noticia)
        {
            if (noticia == null)
                throw new ArgumentNullException(nameof(noticia));
            _bandeja.Add(noticia);
        }
    }
}
