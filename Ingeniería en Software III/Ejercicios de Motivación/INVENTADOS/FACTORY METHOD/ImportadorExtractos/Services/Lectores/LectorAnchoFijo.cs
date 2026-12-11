using System;
using System.Collections.Generic;
using System.Globalization;
using Domain;

namespace Services.Lectores
{
    /// <summary>
    /// Registro de ancho fijo, típico de sistemas viejos:
    /// [0-7] fecha yyyyMMdd | [8] D/C | [9-20] importe en centavos (12) | [21-30] referencia (10) | [31..] descripción
    /// </summary>
    public class LectorAnchoFijo : ILectorExtracto
    {
        private const int LargoMinimo = 31;

        public string Formato => "Ancho fijo (yyyyMMdd|D/C|centavos|ref)";

        public IEnumerable<RegistroLeido> Leer(string banco, string contenido)
        {
            string[] lineas = (contenido ?? string.Empty).Replace("\r", "").Split('\n');
            for (int i = 0; i < lineas.Length; i++)
            {
                string l = lineas[i];
                if (string.IsNullOrWhiteSpace(l)) continue;
                int nro = i + 1;
                if (l.Length < LargoMinimo)
                {
                    yield return RegistroLeido.ConError(nro, $"registro de {l.Length} caracteres (mínimo {LargoMinimo})");
                    continue;
                }
                if (!DateTime.TryParseExact(l.Substring(0, 8), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
                {
                    yield return RegistroLeido.ConError(nro, $"fecha inválida '{l.Substring(0, 8)}'");
                    continue;
                }
                char tipo = l[8];
                if (tipo != 'D' && tipo != 'C')
                {
                    yield return RegistroLeido.ConError(nro, $"tipo '{tipo}' desconocido (D = débito, C = crédito)");
                    continue;
                }
                if (!long.TryParse(l.Substring(9, 12), NumberStyles.None, CultureInfo.InvariantCulture, out long centavos))
                {
                    yield return RegistroLeido.ConError(nro, $"importe inválido '{l.Substring(9, 12)}'");
                    continue;
                }
                decimal importe = centavos / 100m * (tipo == 'D' ? -1 : 1);
                yield return Registros.Crear(banco, nro, fecha, l.Substring(31), importe, l.Substring(21, 10));
            }
        }
    }
}
