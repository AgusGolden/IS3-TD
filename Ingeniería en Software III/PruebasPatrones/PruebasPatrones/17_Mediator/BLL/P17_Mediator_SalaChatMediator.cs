using System.Collections.Generic;
using PruebasPatrones.P17_Mediator.Domain;

namespace PruebasPatrones.P17_Mediator.BLL
{
    public class P17_Mediator_SalaChatMediator : P17_Mediator_IChatMediator
    {
        private readonly List<P17_Mediator_UsuarioChat> _usuarios = new List<P17_Mediator_UsuarioChat>();
    
        public void RegistrarUsuario(P17_Mediator_UsuarioChat usuario)
        {
            if (usuario == null) throw new System.ArgumentNullException(nameof(usuario));
            if (_usuarios.Contains(usuario)) return;
            _usuarios.Add(usuario);
        }
    
        public IList<string> EnviarMensaje(string mensaje, P17_Mediator_UsuarioChat emisor)
        {
            if (emisor == null) throw new System.ArgumentNullException(nameof(emisor));
            if (string.IsNullOrWhiteSpace(mensaje)) throw new System.ArgumentException("El mensaje no puede estar vacío.", nameof(mensaje));
            if (!_usuarios.Contains(emisor)) throw new System.InvalidOperationException("El emisor debe estar registrado en la sala.");
            var lineas = new List<string>();
            foreach (P17_Mediator_UsuarioChat usuario in _usuarios)
            {
                if (usuario != emisor)
                {
                    lineas.Add(usuario.Recibir(mensaje, emisor.Nombre));
                }
            }
            return lineas;
        }
    }
}
