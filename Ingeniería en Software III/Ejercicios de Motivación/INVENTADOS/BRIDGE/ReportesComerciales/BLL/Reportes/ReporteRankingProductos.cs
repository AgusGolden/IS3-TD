using System;
using System.Linq;
using DAL;
using Services.Renderizado;

namespace BLL.Reportes
{
    /// <summary>REFINED ABSTRACTION: los N productos más vendidos del período, con su margen.</summary>
    public class ReporteRankingProductos : Reporte
    {
        private readonly DateTime _desde;
        private readonly DateTime _hasta;
        private readonly int _top;
        private readonly VentaDAL _ventas = new VentaDAL();
        private readonly ProductoDAL _productos = new ProductoDAL();

        public ReporteRankingProductos(IRenderizador renderizador, DateTime desde, DateTime hasta, int top) : base(renderizador)
        {
            if (top < 1) throw new ArgumentException("El ranking necesita al menos un puesto.");
            _desde = desde;
            _hasta = hasta;
            _top = top;
        }

        public override string Titulo => $"Top {_top} productos";

        protected override void EscribirCuerpo(IRenderizador salida)
        {
            var ranking = _ventas.ObtenerEntre(_desde, _hasta)
                .GroupBy(v => v.CodigoProducto)
                .Select(g =>
                {
                    var p = _productos.ObtenerPorCodigo(g.Key);
                    decimal facturado = g.Sum(v => v.Importe);
                    decimal costo = g.Sum(v => v.Cantidad) * (p?.Costo ?? 0m);
                    return new { Nombre = p?.Nombre ?? g.Key, Unidades = g.Sum(v => v.Cantidad), Facturado = facturado, Margen = facturado == 0 ? 0m : (facturado - costo) / facturado };
                })
                .OrderByDescending(x => x.Facturado)
                .Take(_top)
                .ToList();

            salida.Nota($"Período: {_desde:dd/MM/yyyy} al {_hasta:dd/MM/yyyy}");
            salida.Tabla(new[]
            {
                new Columna("#", TipoDato.Entero),
                new Columna("Producto"),
                new Columna("Unidades", TipoDato.Entero),
                new Columna("Facturado", TipoDato.Moneda),
                new Columna("Margen", TipoDato.Porcentaje)
            });
            for (int i = 0; i < ranking.Count; i++)
                salida.Fila(new object[] { i + 1, ranking[i].Nombre, ranking[i].Unidades, ranking[i].Facturado, ranking[i].Margen });
        }
    }
}
