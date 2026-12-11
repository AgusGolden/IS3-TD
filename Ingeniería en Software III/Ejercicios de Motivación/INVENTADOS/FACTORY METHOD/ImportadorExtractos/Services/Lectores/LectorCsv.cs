using System;
using System.Collections.Generic;
using System.Globalization;
using Domain;

namespace Services.Lectores
{
    /// <summary>CSV configurable: separador, formato de fecha, cultura numérica y si tiene encabezado.</summary>
    public class LectorCsv : ILectorExtracto
    {
        private readonly char _separador;
        private readonly string _formatoFecha;
        private readonly CultureInfo _cultura;
        private readonly bool _tieneEncabezado;

        public LectorCsv(char separador, string formatoFecha, CultureInfo cultura, bool tieneEncabezado)
        {
            _separador = separador;
            _formatoFecha = formatoFecha;
            _cultura = cultura;
            _tieneEncabezado = tieneEncabezado;
        }

        public string Formato => $"CSV ('{_separador}', {_formatoFecha})";

        public IEnumerable<RegistroLeido> Leer(string banco, string contenido)
        {
            string[] lineas = (contenido ?? string.Empty).Replace("\r", "").Split('\n');
            for (int i = _tieneEncabezado ? 1 : 0; i < lineas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                int nro = i + 1;
                string[] campos = lineas[i].Split(_separador);
                if (campos.Length != 4)
                {
                    yield return RegistroLeido.ConError(nro, $"se esperaban 4 campos y hay {campos.Length}");
                    continue;
                }
                if (!DateTime.TryParseExact(campos[0].Trim(), _formatoFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
                {
                    yield return RegistroLeido.ConError(nro, $"fecha inválida '{campos[0]}'");
                    continue;
                }
                if (!decimal.TryParse(campos[2].Trim(), NumberStyles.Number, _cultura, out decimal importe))
                {
                    yield return RegistroLeido.ConError(nro, $"importe inválido '{campos[2]}'");
                    continue;
                }
                yield return Registros.Crear(banco, nro, fecha, campos[1], importe, campos[3]);
            }
        }
    }
}
