using System;
using Domain;
using DAL;
using Services.Bitacora;
using Services.Configuracion;
using Services.Seguridad;
using Services.Sesion;

namespace BLL
{
    public class LoginBLL
    {
        private readonly UsuarioDAL _dal = new UsuarioDAL();

        public Usuario Login(string nombreUsuario, string clave)
        {
            Usuario usuario = _dal.ObtenerPorNombre(nombreUsuario);

            // Mismo mensaje para "no existe" y "clave incorrecta": no se revela qué usuarios existen.
            if (usuario == null)
            {
                Bitacora.Instancia.Registrar($"Login fallido: usuario '{nombreUsuario}' inexistente.");
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");
            }
            if (usuario.Bloqueado)
            {
                Bitacora.Instancia.Registrar($"Login rechazado: '{usuario.NombreUsuario}' está bloqueado.");
                throw new UnauthorizedAccessException("El usuario está bloqueado. Contactar al administrador.");
            }
            if (usuario.HashClave != CryptoManager.Hash(clave))
            {
                usuario.RegistrarIntentoFallido(ConfiguracionClinica.Instancia.MaximoIntentosLogin);
                _dal.Actualizar(usuario);
                Bitacora.Instancia.Registrar(
                    $"Login fallido para '{usuario.NombreUsuario}' (intento {usuario.IntentosFallidos}){(usuario.Bloqueado ? ": usuario bloqueado" : "")}.");
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");
            }

            SessionManager.Instancia.Login(usuario);   // si ya hay sesión, falla acá
            usuario.ReiniciarIntentos();
            _dal.Actualizar(usuario);
            Bitacora.Instancia.Registrar("Inicio de sesión.");
            return usuario;
        }

        public void Logout()
        {
            Bitacora.Instancia.Registrar("Cierre de sesión.");
            SessionManager.Instancia.Logout();
        }
    }
}
