using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Services.Seguridad
{
    /// <summary>
    /// AES-256. Cada encriptación usa un IV aleatorio que viaja al principio del resultado
    /// (el IV no es secreto). La clave la provee quien lo crea; en producción saldría
    /// de un almacén seguro, nunca escrita en el código.
    /// </summary>
    public class AesEncriptador : IEncriptador
    {
        private const int TamanioClave = 32;
        private readonly byte[] _clave;

        public AesEncriptador(byte[] clave)
        {
            if (clave == null || clave.Length != TamanioClave)
                throw new ArgumentException($"La clave debe tener {TamanioClave} bytes.", nameof(clave));
            _clave = (byte[])clave.Clone();
        }

        public static byte[] GenerarClave()
        {
            var clave = new byte[TamanioClave];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(clave);
            return clave;
        }

        public string Encriptar(string textoPlano)
        {
            if (textoPlano == null)
                throw new ArgumentNullException(nameof(textoPlano));

            using (Aes aes = Aes.Create())
            {
                aes.Key = _clave;
                aes.GenerateIV();

                using (var salida = new MemoryStream())
                {
                    salida.Write(aes.IV, 0, aes.IV.Length);
                    using (var cripto = new CryptoStream(salida, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] datos = Encoding.UTF8.GetBytes(textoPlano);
                        cripto.Write(datos, 0, datos.Length);
                    }
                    return Convert.ToBase64String(salida.ToArray());
                }
            }
        }

        public string Desencriptar(string textoEncriptado)
        {
            if (textoEncriptado == null)
                throw new ArgumentNullException(nameof(textoEncriptado));

            byte[] todo = Convert.FromBase64String(textoEncriptado);
            using (Aes aes = Aes.Create())
            {
                int largoIv = aes.BlockSize / 8;
                var iv = new byte[largoIv];
                Array.Copy(todo, iv, largoIv);

                aes.Key = _clave;
                aes.IV = iv;

                using (var entrada = new MemoryStream(todo, largoIv, todo.Length - largoIv))
                using (var cripto = new CryptoStream(entrada, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (var lector = new StreamReader(cripto, Encoding.UTF8))
                    return lector.ReadToEnd();
            }
        }
    }
}
