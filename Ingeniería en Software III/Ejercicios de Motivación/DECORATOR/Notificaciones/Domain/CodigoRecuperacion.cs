using System;

namespace Domain
{
    /// <summary>
    /// Código de un solo uso para restablecer la contraseña.
    /// Se guarda el HASH del código, nunca el código en texto plano.
    /// </summary>
    public class CodigoRecuperacion
    {
        public CodigoRecuperacion(string email, string hashCodigo, DateTime vence)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email es obligatorio.", nameof(email));
            if (string.IsNullOrWhiteSpace(hashCodigo))
                throw new ArgumentException("El hash es obligatorio.", nameof(hashCodigo));

            Email = email;
            HashCodigo = hashCodigo;
            Vence = vence;
        }

        public string Email { get; }
        public string HashCodigo { get; }
        public DateTime Vence { get; }

        public bool EstaVencido(DateTime ahora) => ahora > Vence;
    }
}
