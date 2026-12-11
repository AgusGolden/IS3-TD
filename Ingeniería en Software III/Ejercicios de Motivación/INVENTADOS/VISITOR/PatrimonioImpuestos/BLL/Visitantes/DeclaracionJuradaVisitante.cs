using System.Globalization;
using System.Text;
using Domain.Bienes;

namespace BLL.Visitantes
{
    /// <summary>CONCRETE VISITOR 4: arma el texto del formulario, con los datos propios de cada tipo de bien.</summary>
    public class DeclaracionJuradaVisitante : IVisitanteBien
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");
        private readonly ReglasValuacion _reglas;
        private readonly StringBuilder _texto = new StringBuilder();
        private int _renglon;

        public DeclaracionJuradaVisitante(ReglasValuacion reglas)
        {
            _reglas = reglas;
        }

        public string Texto => _texto.ToString();

        public void Visitar(Inmueble i)
            => Renglon("INMUEBLE", $"partida {(string.IsNullOrEmpty(i.Partida) ? "(sin dato)" : i.Partida)}{(i.CasaHabitacion ? ", casa-habitación" : "")}", _reglas.Valor(i));

        public void Visitar(Automotor a)
            => Renglon("AUTOMOTOR", $"dominio {a.Dominio}, modelo {a.Modelo}", _reglas.Valor(a));

        public void Visitar(CuentaBancaria c)
            => Renglon("DEPÓSITO", $"{c.Banco}, {c.Moneda} {c.Saldo.ToString("N2", Ar)}{(c.EnElPais ? "" : ", exterior")}", _reglas.Valor(c));

        public void Visitar(PlazoFijo p)
            => Renglon("PLAZO FIJO", $"capital {p.Capital.ToString("N0", Ar)} + interés {p.InteresDevengadoAl(_reglas.FechaCierre).ToString("N2", Ar)}", _reglas.Valor(p));

        public void Visitar(TenenciaAcciones t)
            => Renglon("ACCIONES", $"{t.Especie} x {t.Cantidad} a {t.Moneda} {t.Cotizacion.ToString("N2", Ar)}", _reglas.Valor(t));

        private void Renglon(string rubro, string detalle, decimal valor)
            => _texto.AppendLine($"{++_renglon,2}. {rubro,-10} {detalle,-46} {valor.ToString("C2", Ar),18}");
    }
}
