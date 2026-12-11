using System;
using Services.Seguridad;
using Domain;

namespace BLL.Decoradores
{
    /// <summary>Encripta el cuerpo antes de pasarlo al siguiente.</summary>
    public class EncriptacionDecorator : NotificadorDecorator
    {
        private readonly IEncriptador _encriptador;

        public EncriptacionDecorator(INotificador interno, IEncriptador encriptador) : base(interno)
        {
            _encriptador = encriptador ?? throw new ArgumentNullException(nameof(encriptador));
        }

        public override void Enviar(Mensaje mensaje)
        {
            if (mensaje == null)
                throw new ArgumentNullException(nameof(mensaje));
            if (mensaje.Encriptado)
                throw new InvalidOperationException("El mensaje ya está encriptado: el decorador se aplicó dos veces.");

            base.Enviar(mensaje.ConCuerpo(_encriptador.Encriptar(mensaje.Cuerpo), encriptado: true));
        }
    }
}
