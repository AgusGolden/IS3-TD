using System;
using System.Collections.Generic;
using System.Threading;
using Domain;
using Services.Sesion;

namespace Services.Bitacora
{
    /// <summary>
    /// SINGLETON con inicialización temprana: el CLR garantiza que el inicializador
    /// estático corre una sola vez y de forma thread-safe.
    /// Si hubiera dos bitácoras, la numeración correlativa dejaría de ser única.
    /// </summary>
    public sealed class Bitacora
    {
        private static readonly Bitacora _instancia = new Bitacora();

        private readonly List<EntradaBitacora> _entradas = new List<EntradaBitacora>();
        private readonly object _lock = new object();
        private long _ultimoNumero;

        // Constructor estático explícito: evita que el compilador marque la clase como
        // beforefieldinit, así la instancia se crea al primer uso de la clase.
        static Bitacora() { }

        private Bitacora() { }

        public static Bitacora Instancia => _instancia;

        public EntradaBitacora Registrar(string mensaje)
        {
            // El usuario se obtiene del otro singleton: la BLL no tiene que pasarlo.
            string usuario = SessionManager.Instancia.Usuario?.NombreUsuario ?? "anónimo";
            long numero = Interlocked.Increment(ref _ultimoNumero);
            var entrada = new EntradaBitacora(numero, DateTime.Now, usuario, mensaje);
            lock (_lock)
                _entradas.Add(entrada);
            return entrada;
        }

        public IReadOnlyList<EntradaBitacora> Entradas()
        {
            lock (_lock)
                return _entradas.ToArray();
        }
    }
}
