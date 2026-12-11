using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using Domain;
using Services.Renderizado;

namespace BLL.Reportes
{
    /// <summary>REFINED ABSTRACTION: ventas de un período agrupadas por vendedor, con su participación.</summary>
    public class ReporteVentasPorVendedor : Reporte
    {
        private readonly DateTime _desde;
        private readonly DateTime _hasta;
        private readonly VentaDAL _ventas = new VentaDAL();

        public ReporteVentasPorVendedor(IRenderizador renderizador, DateTime desde, DateTime hasta) : base(renderizador)
        {
            if (desde > hasta) throw new ArgumentException("El período está invertido.");
            _desde = desde;
            _hasta = hasta;
        }

        public override string Titulo => "Ventas por vendedor";

        protected override void EscribirCuerpo(IRenderizador salida)
        {
            IReadOnlyList<Venta> ventas = _ventas.ObtenerEntre(_desde, _hasta);
            decimal total = ventas.Sum(v => v.Importe);

            salida.Nota($"Período: {_desde:dd/MM/yyyy} al {_hasta:dd/MM/yyyy} ({ventas.Count} operaciones)");
            salida.Tabla(new[]
            {
                new Columna("Vendedor"),
                new Columna("Operaciones", TipoDato.Entero),
                new Columna("Unidades", TipoDato.Entero),
                new Columna("Facturado", TipoDato.Moneda),
                new Columna("Participación", TipoDato.Porcentaje)
            });
            foreach (var g in ventas.GroupBy(v => v.Vendedor)
                                    .Select(g => new { Vendedor = g.Key, Ops = g.Count(), Unidades = g.Sum(v => v.Cantidad), Total = g.Sum(v => v.Importe) })
                                    .OrderByDescending(x => x.Total))
            {
                salida.Fila(new object[] { g.Vendedor, g.Ops, g.Unidades, g.Total, total == 0 ? 0m : g.Total / total });
            }
            salida.Total("Total facturado", total, TipoDato.Moneda);
        }
    }
}
