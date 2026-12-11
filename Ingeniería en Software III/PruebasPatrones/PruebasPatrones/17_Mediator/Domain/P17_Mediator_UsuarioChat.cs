using System;

namespace PruebasPatrones.P17_Mediator.Domain
{
    public class P17_Mediator_UsuarioChat
    {
        private readonly P17_Mediator_IChatMediator _mediador;
        public string Nombre { get; private set; }
    
        public P17_Mediator_UsuarioChat(string nombre, P17_Mediator_IChatMediator mediador)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new System.ArgumentException("El nombre es obligatorio.", nameof(nombre));
            if (mediador == null) throw new System.ArgumentNullException(nameof(mediador));
            Nombre = nombre;
            _mediador = mediador;
        }
    
        public System.Collections.Generic.IList<string> Enviar(string mensaje)
        {
            var lineas = new System.Collections.Generic.List<string> { $"[{Nombre} envía]: {mensaje}" };
            lineas.AddRange(_mediador.EnviarMensaje(mensaje, this));
            return lineas;
        }
    
        public string Recibir(string mensaje, string deQuien)
        {
            return $"  -> [{Nombre} recibió de {deQuien}]: {mensaje}";
        }
    }
}
