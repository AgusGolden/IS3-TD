using System.Security.Cryptography;
using System.Text;

namespace Services.Seguridad
{
    /// <summary>
    /// Clase estática, NO singleton: no tiene estado ni necesita una instancia
    /// (no implementa interfaces ni se pasa como objeto). Ver README.
    /// </summary>
    public static class CryptoManager
    {
        public static string Hash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto ?? string.Empty));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
