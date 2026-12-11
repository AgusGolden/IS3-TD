using System;
using System.Collections.Generic;

namespace Domain
{
    /// <summary>
    /// Subject del Observer. Mantiene sus suscriptores y, al publicar, les avisa a todos.
    /// Solo conoce la interfaz IObservadorNoticias, no a los usuarios concretos.
    /// </summary>
    public class Revista
    {
        private readonly List<IObservadorNoticias> _suscriptores = new List<IObservadorNoticias>();

        public Revista(string nombre, Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));

            Nombre = nombre;
            Categoria = categoria;
        }

        public string Nombre { get; }
        public Categoria Categoria { get; }
        public int CantidadSuscriptores => _suscriptores.Count;

        public bool EstaSuscripto(IObservadorNoticias observador) => _suscriptores.Contains(observador);

        public void Suscribir(IObservadorNoticias observador)
        {
            if (observador == null)
                throw new ArgumentNullException(nameof(observador));
            if (EstaSuscripto(observador))
                throw new InvalidOperationException($"Ya está suscripto a {Nombre}.");

            _suscriptores.Add(observador);
        }

        public void Desuscribir(IObservadorNoticias observador)
        {
            if (!_suscriptores.Remove(observador))
                throw new InvalidOperationException($"No estaba suscripto a {Nombre}.");
        }

        /// <summary>Publica la noticia y notifica a todos. Devuelve cuántos fueron notificados.</summary>
        public int Publicar(Noticia noticia)
        {
            if (noticia == null)
                throw new ArgumentNullException(nameof(noticia));
            if (noticia.Categoria != Categoria)
                throw new ArgumentException($"{Nombre} solo publica noticias de {Categoria}.", nameof(noticia));

            // Copia: un suscriptor podría desuscribirse al recibir la notificación.
            IObservadorNoticias[] destinatarios = _suscriptores.ToArray();
            foreach (IObservadorNoticias suscriptor in destinatarios)
                suscriptor.Notificar(noticia);

            return destinatarios.Length;
        }
    }
}
