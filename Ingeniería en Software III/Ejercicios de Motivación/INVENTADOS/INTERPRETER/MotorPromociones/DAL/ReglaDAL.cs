using System.Collections.Generic;
using System.Linq;
using Domain.Compras;

namespace DAL
{
    /// <summary>Las reglas se guardan como TEXTO: Marketing las cambia sin recompilar el sistema.</summary>
    public class ReglaDAL
    {
        private static readonly List<ReglaPromocion> _tabla = new List<ReglaPromocion>
        {
            new ReglaPromocion("Socios 10 %", "es_socio", 0.10m, acumulable: true),
            new ReglaPromocion("Martes de bebidas",
                "dia = 'martes' Y categorias INCLUYE 'bebidas'", 0.15m, acumulable: false),
            new ReglaPromocion("Compra grande con débito",
                "total >= 100000 Y (medio_pago = 'debito' O medio_pago = 'transferencia')", 0.12m, acumulable: false),
            new ReglaPromocion("Patagonia sin almacén",
                "(provincia = 'Neuquén' O provincia = 'Chubut') Y NO categorias INCLUYE 'almacen'", 0.08m, acumulable: true),
            new ReglaPromocion("Mayorista", "cantidad_items >= 24 Y total > 50000", 0.20m, acumulable: false),
            // Regla mal cargada a propósito: compara un texto con un número (falla al evaluar, no al parsear).
            new ReglaPromocion("Regla con error de tipos", "provincia > 3", 0.50m, acumulable: true),
        };

        public IReadOnlyList<ReglaPromocion> ObtenerTodas() => _tabla.ToList();

        public void Insertar(ReglaPromocion regla) => _tabla.Add(regla);
    }
}
