using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Services.Aspectos;
using Domain;

namespace BLL
{
    /// <summary>
    /// Restablecimiento de contraseña por correo. Recibe un INotificador ya armado:
    /// no sabe si es Email solo o Email con prioridad + historial (eso lo decide quien
    /// compone los decoradores).
    /// </summary>
    public class RecuperacionPasswordBLL
    {
        private static readonly TimeSpan Vigencia = TimeSpan.FromMinutes(15);
        private static readonly Regex FormatoEmail = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        private readonly INotificador _notificador;
        private readonly ICodigoRecuperacionRepository _codigos;

        public RecuperacionPasswordBLL(INotificador notificador, ICodigoRecuperacionRepository codigos)
        {
            _notificador = notificador ?? throw new ArgumentNullException(nameof(notificador));
            _codigos = codigos ?? throw new ArgumentNullException(nameof(codigos));
        }

        [Bitacora]
        public void SolicitarRestablecimiento(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !FormatoEmail.IsMatch(email))
                throw new ArgumentException("El email no tiene un formato válido.", nameof(email));

            string codigo = GenerarCodigo();
            _codigos.Guardar(new CodigoRecuperacion(email, Hash(email, codigo), DateTime.Now.Add(Vigencia)));

            var mensaje = new Mensaje(
                email,
                "Restablecimiento de contraseña",
                $"Recibimos un pedido para restablecer tu contraseña.\r\n\r\n" +
                $"Tu código es: {codigo}\r\n\r\n" +
                $"Vence en {Vigencia.TotalMinutes} minutos. Si no lo pediste, ignorá este correo.");

            _notificador.Enviar(mensaje);
        }

        /// <summary>Valida el código. Es de un solo uso: si es correcto, se descarta.</summary>
        [Bitacora]
        public bool ValidarCodigo(string email, string codigo)
        {
            CodigoRecuperacion guardado = _codigos.Obtener(email);
            if (guardado == null || string.IsNullOrWhiteSpace(codigo))
                return false;

            if (guardado.EstaVencido(DateTime.Now))
            {
                _codigos.Eliminar(email);
                return false;
            }

            if (guardado.HashCodigo != Hash(email, codigo.Trim()))
                return false;

            _codigos.Eliminar(email);
            return true;
        }

        private static string GenerarCodigo()
        {
            var bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(bytes);
            return (BitConverter.ToUInt32(bytes, 0) % 1000000).ToString("D6");
        }

        private static string Hash(string email, string codigo)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] datos = Encoding.UTF8.GetBytes(email.ToLowerInvariant() + ":" + codigo);
                return Convert.ToBase64String(sha.ComputeHash(datos));
            }
        }
    }
}
