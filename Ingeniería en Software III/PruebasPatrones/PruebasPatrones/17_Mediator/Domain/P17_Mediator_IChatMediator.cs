using System;

namespace PruebasPatrones.P17_Mediator.Domain
{
    public interface P17_Mediator_IChatMediator
    {
        void RegistrarUsuario(P17_Mediator_UsuarioChat usuario);
        System.Collections.Generic.IList<string> EnviarMensaje(string mensaje, P17_Mediator_UsuarioChat emisor);
    }
}
