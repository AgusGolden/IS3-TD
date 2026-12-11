using System;
using System.Collections.Generic;
using Domain.Bienes;

namespace BLL.Visitantes
{
    /// <summary>
    /// CONCRETE VISITOR 2: impuesto sobre el patrimonio (SIMPLIFICADO, con valores FICTICIOS).
    /// Cada tipo de bien tiene su propia regla de exención; por eso conviene un método por tipo.
    /// </summary>
    public class ImpuestoPatrimonioVisitante : IVisitanteBien
    {
        public const decimal MinimoNoImponible = 290000000m;
        public const decimal TopeExencionCasaHabitacion = 350000000m;

        // Escala sobre el excedente del mínimo: (hasta cuánto del excedente, alícuota)
        private static readonly Tuple<decimal, decimal>[] Escala =
        {
            Tuple.Create(200000000m, 0.005m),
            Tuple.Create(600000000m, 0.0075m),
            Tuple.Create(decimal.MaxValue, 0.01m),
        };

        private readonly ReglasValuacion _reglas;
        private readonly List<string> _exenciones = new List<string>();

        public ImpuestoPatrimonioVisitante(ReglasValuacion reglas)
        {
            _reglas = reglas;
        }

        public decimal BaseGravada { get; private set; }
        public decimal Exento { get; private set; }
        public IReadOnlyList<string> Exenciones => _exenciones;

        public void Visitar(Inmueble inmueble)
        {
            decimal valor = _reglas.Valor(inmueble);
            if (!inmueble.CasaHabitacion)
            {
                BaseGravada += valor;
                return;
            }
            decimal exento = Math.Min(valor, TopeExencionCasaHabitacion);
            Exentar(inmueble, exento, "casa-habitación");
            BaseGravada += valor - exento;
        }

        public void Visitar(Automotor automotor) => BaseGravada += _reglas.Valor(automotor);

        public void Visitar(CuentaBancaria cuenta)
        {
            decimal valor = _reglas.Valor(cuenta);
            if (cuenta.EnElPais && cuenta.Moneda == Moneda.ARS)
                Exentar(cuenta, valor, "depósito en pesos en el país");
            else
                BaseGravada += valor;
        }

        public void Visitar(PlazoFijo plazoFijo) => Exentar(plazoFijo, _reglas.Valor(plazoFijo), "plazo fijo en pesos en el país");

        public void Visitar(TenenciaAcciones acciones)
        {
            decimal valor = _reglas.Valor(acciones);
            if (acciones.EmisorArgentino)
                Exentar(acciones, valor, "acciones de emisor argentino: paga la sociedad como responsable sustituto");
            else
                BaseGravada += valor;
        }

        public decimal Excedente => Math.Max(0m, BaseGravada - MinimoNoImponible);

        /// <summary>Se llama DESPUÉS de visitar todos los bienes: el visitante acumuló el estado necesario.</summary>
        public decimal Impuesto()
        {
            decimal restante = Excedente, desde = 0m, total = 0m;
            foreach (Tuple<decimal, decimal> tramo in Escala)
            {
                if (restante <= 0) break;
                decimal enTramo = Math.Min(restante, tramo.Item1 - desde);
                total += enTramo * tramo.Item2;
                restante -= enTramo;
                desde = tramo.Item1;
            }
            return decimal.Round(total, 2);
        }

        private void Exentar(Bien bien, decimal monto, string motivo)
        {
            if (monto <= 0) return;
            Exento += monto;
            _exenciones.Add($"{bien.Descripcion}: {motivo}");
        }
    }
}
