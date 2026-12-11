using System;
using System.Collections.Generic;
using DAL;
using Domain;

namespace BLL
{
    public class CatalogoBLL
    {
        private readonly CatalogoDAL _dal = new CatalogoDAL();

        public ItemCatalogo Obtener(string codigo)
            => _dal.Obtener(codigo) ?? throw new KeyNotFoundException($"No existe el ítem '{codigo}'.");

        public IReadOnlyList<ItemCatalogo> Listar() => _dal.ObtenerTodos();

        /// <summary>Crea un kit nuevo a partir de (código, cantidad). Las reglas de ciclo las aplica el propio Kit.</summary>
        public Kit CrearKit(string codigo, string nombre, decimal descuento, params Tuple<string, int>[] componentes)
        {
            if (_dal.Obtener(codigo) != null)
                throw new InvalidOperationException($"Ya existe un ítem con código {codigo}.");
            if (componentes == null || componentes.Length == 0)
                throw new InvalidOperationException("Un kit necesita al menos un componente.");

            var kit = new Kit(codigo, nombre, descuento);
            foreach (Tuple<string, int> c in componentes)
                kit.Agregar(Obtener(c.Item1), c.Item2);
            _dal.Insertar(kit);
            return kit;
        }

        /// <summary>Agrega un ítem existente a un kit existente.</summary>
        public void AgregarAKit(string codigoKit, string codigoItem, int cantidad)
        {
            if (!(Obtener(codigoKit) is Kit kit))
                throw new InvalidOperationException($"{codigoKit} es un producto, no un kit: no puede tener componentes.");
            kit.Agregar(Obtener(codigoItem), cantidad);
        }
    }
}
