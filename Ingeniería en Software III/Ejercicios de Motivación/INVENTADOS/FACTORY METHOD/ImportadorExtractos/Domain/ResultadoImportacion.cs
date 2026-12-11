using System.Collections.Generic;

namespace Domain
{
    public class ResultadoImportacion
    {
        private readonly List<string> _errores = new List<string>();

        public ResultadoImportacion(string banco, string formato)
        {
            Banco = banco;
            Formato = formato;
        }

        public string Banco { get; }
        public string Formato { get; }
        public int Importados { get; private set; }
        public int Duplicados { get; private set; }
        public decimal NetoImportado { get; private set; }
        public IReadOnlyList<string> Errores => _errores;

        public void SumarImportado(Movimiento m)
        {
            Importados++;
            NetoImportado += m.Importe;
        }

        public void SumarDuplicado() => Duplicados++;

        public void AgregarError(int linea, string motivo) => _errores.Add($"línea {linea}: {motivo}");
    }
}
