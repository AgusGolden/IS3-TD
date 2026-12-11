using System.Linq;
using DAL;
using Domain;
using Services.Renderizado;

namespace BLL.Reportes
{
    /// <summary>REFINED ABSTRACTION: productos en o bajo el mínimo y lo que cuesta reponerlos.</summary>
    public class ReporteStockCritico : Reporte
    {
        private readonly ProductoDAL _productos = new ProductoDAL();

        public ReporteStockCritico(IRenderizador renderizador) : base(renderizador) { }

        public override string Titulo => "Stock crítico";

        protected override void EscribirCuerpo(IRenderizador salida)
        {
            var criticos = _productos.ObtenerTodos().Where(p => p.EsCritico).OrderBy(p => p.Stock - p.StockMinimo).ToList();

            salida.Nota("Se repone hasta el doble del stock mínimo.");
            salida.Tabla(new[]
            {
                new Columna("Código"),
                new Columna("Producto"),
                new Columna("Stock", TipoDato.Entero),
                new Columna("Mínimo", TipoDato.Entero),
                new Columna("A reponer", TipoDato.Entero),
                new Columna("Costo reposición", TipoDato.Moneda)
            });
            foreach (Producto p in criticos)
                salida.Fila(new object[] { p.Codigo, p.Nombre, p.Stock, p.StockMinimo, p.UnidadesAReponer, p.UnidadesAReponer * p.Costo });

            salida.Total("Productos críticos", criticos.Count, TipoDato.Entero);
            salida.Total("Inversión necesaria", criticos.Sum(p => p.UnidadesAReponer * p.Costo), TipoDato.Moneda);
        }
    }
}
