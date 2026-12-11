using System;
using System.Collections.Generic;
using DAL;
using Domain;

namespace BLL
{
    /// <summary>
    /// Cotiza y vende cualquier ítem del catálogo sin preguntar si es producto o kit.
    /// </summary>
    public class VentaBLL
    {
        public const decimal EnvioBase = 2500m;
        public const decimal EnvioPorKg = 900m;

        private readonly CatalogoDAL _dal = new CatalogoDAL();

        public decimal CotizarEnvio(ItemCatalogo item, int cantidad)
            => EnvioBase + decimal.Round(item.PesoKg * cantidad * EnvioPorKg, 2);

        /// <summary>Todo o nada: primero verifica el stock de TODAS las hojas y recién después descuenta.</summary>
        public decimal Vender(string codigo, int cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
            ItemCatalogo item = _dal.Obtener(codigo) ?? throw new KeyNotFoundException($"No existe el ítem '{codigo}'.");

            IDictionary<Producto, int> necesarios = item.Explotar(cantidad);
            var faltantes = new List<string>();
            foreach (KeyValuePair<Producto, int> p in necesarios)
                if (p.Key.Stock < p.Value)
                    faltantes.Add($"{p.Key.Nombre} (faltan {p.Value - p.Key.Stock})");
            if (faltantes.Count > 0)
                throw new InvalidOperationException($"Stock insuficiente para {cantidad} x {item.Nombre}: {string.Join(", ", faltantes)}.");

            foreach (KeyValuePair<Producto, int> p in necesarios)
                p.Key.DescontarStock(p.Value);

            return item.Precio * cantidad + CotizarEnvio(item, cantidad);
        }
    }
}
