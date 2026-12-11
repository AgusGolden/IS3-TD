using System;
using System.Collections.Generic;
using System.Globalization;
using Domain;

namespace Services.Lectores
{
    /// <summary>
    /// Bloques "clave=valor" separados por una línea en blanco (fechas ISO, punto decimal):
    ///   id=...  fecha=2026-12-01  detalle=...  monto=-1500.50
    /// </summary>
    public class LectorClaveValor : ILectorExtracto
    {
        public string Formato => "Bloques clave=valor (ISO)";

        public IEnumerable<RegistroLeido> Leer(string banco, string contenido)
        {
            string[] lineas = (contenido ?? string.Empty).Replace("\r", "").Split('\n');
            var bloque = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            int inicioBloque = 0;

            for (int i = 0; i <= lineas.Length; i++)
            {
                string l = i < lineas.Length ? lineas[i].Trim() : string.Empty;
                if (l.Length > 0)
                {
                    if (bloque.Count == 0) inicioBloque = i + 1;
                    int igual = l.IndexOf('=');
                    if (igual > 0) bloque[l.Substring(0, igual).Trim()] = l.Substring(igual + 1).Trim();
                    continue;
                }
                if (bloque.Count == 0) continue;

                yield return Convertir(banco, inicioBloque, bloque);
                bloque.Clear();
            }
        }

        private static RegistroLeido Convertir(string banco, int nro, Dictionary<string, string> b)
        {
            foreach (string clave in new[] { "id", "fecha", "detalle", "monto" })
                if (!b.ContainsKey(clave))
                    return RegistroLeido.ConError(nro, $"falta la clave '{clave}'");

            if (!DateTime.TryParseExact(b["fecha"], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
                return RegistroLeido.ConError(nro, $"fecha inválida '{b["fecha"]}'");
            if (!decimal.TryParse(b["monto"], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal monto))
                return RegistroLeido.ConError(nro, $"monto inválido '{b["monto"]}'");

            return Registros.Crear(banco, nro, fecha, b["detalle"], monto, b["id"]);
        }
    }
}
