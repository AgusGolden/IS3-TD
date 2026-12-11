using System;
using Domain;

namespace Services.Sesion
{
    /// <summary>
    /// SINGLETON. Una única sesión por aplicación, accesible desde cualquier capa
    /// sin pasarla por parámetro.
    /// - Constructor privado: nadie puede hacer "new SessionManager()".
    /// - Lazy&lt;T&gt;: la instancia se crea recién cuando se pide y la creación es thread-safe.
    /// - sealed: una subclase podría romper la unicidad.
    /// </summary>
    public sealed class SessionManager
    {
        private static readonly Lazy<SessionManager> _instancia =
            new Lazy<SessionManager>(() => new SessionManager());

        private readonly object _lock = new object();
        private Usuario _usuario;

        private SessionManager()
        {
            CantidadDeInstanciasCreadas++;
        }

        public static SessionManager Instancia => _instancia.Value;

        /// <summary>Solo para demostrar en los casos de prueba que el constructor corrió una vez.</summary>
        public static int CantidadDeInstanciasCreadas { get; private set; }

        public Usuario Usuario
        {
            get { lock (_lock) return _usuario; }
        }

        public DateTime? Inicio { get; private set; }

        public bool HaySesion => Usuario != null;

        public void Login(Usuario usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));
            lock (_lock)
            {
                if (_usuario != null)
                    throw new InvalidOperationException(
                        $"Ya hay una sesión iniciada por '{_usuario.NombreUsuario}'. Cerrala antes de ingresar con otro usuario.");
                _usuario = usuario;
                Inicio = DateTime.Now;
            }
        }

        public void Logout()
        {
            lock (_lock)
            {
                if (_usuario == null)
                    throw new InvalidOperationException("No hay ninguna sesión iniciada.");
                _usuario = null;
                Inicio = null;
            }
        }

        /// <summary>Usuario actual o excepción: las operaciones protegidas lo usan como guarda.</summary>
        public Usuario UsuarioRequerido()
        {
            Usuario u = Usuario;
            if (u == null)
                throw new UnauthorizedAccessException("Operación que requiere iniciar sesión.");
            return u;
        }
    }
}
