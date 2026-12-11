using System;
using System.Linq;

namespace Domain.Cuentas
{
    /// <summary>Caja de ahorro en pesos. Se identifica por CBU y tiene un CUIT titular.</summary>
    public class CajaAhorro : Cuenta
    {
        public CajaAhorro(string cbu, string cuit)
        {
            Cbu = SoloDigitos(cbu, 22, "CBU", nameof(cbu));
            Cuit = SoloDigitos(cuit, 11, "CUIT", nameof(cuit));
        }

        public string Cbu { get; }
        public string Cuit { get; }

        public override Moneda Moneda => Moneda.ARS;
        public override string Identificador => Cbu;
        public override string TipoCuenta => "Caja de ahorro $";

        /// <summary>Acepta el valor con guiones o espacios y lo guarda solo con dígitos.</summary>
        private static string SoloDigitos(string valor, int largo, string nombre, string parametro)
        {
            string digitos = new string((valor ?? string.Empty).Where(char.IsDigit).ToArray());
            if (digitos.Length != largo)
                throw new ArgumentException($"El {nombre} debe tener {largo} dígitos.", parametro);
            return digitos;
        }
    }
}
