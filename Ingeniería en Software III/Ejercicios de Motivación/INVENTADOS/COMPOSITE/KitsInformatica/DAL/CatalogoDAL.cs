using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    /// <summary>Catálogo en memoria. En una base sería una tabla de ítems y otra de composición (kit, hijo, cantidad).</summary>
    public class CatalogoDAL
    {
        private static readonly List<ItemCatalogo> _tabla = Inicial();

        public ItemCatalogo Obtener(string codigo) => _tabla.FirstOrDefault(i => i.Codigo == codigo);

        public IReadOnlyList<ItemCatalogo> ObtenerTodos() => _tabla.ToList();

        public void Insertar(ItemCatalogo item) => _tabla.Add(item);

        private static List<ItemCatalogo> Inicial()
        {
            var teclado = new Producto("TEC-01", "Teclado mecánico", 85000m, 0.9m, 20);
            var mouse = new Producto("MOU-01", "Mouse inalámbrico", 32000m, 0.1m, 30);
            var monitor = new Producto("MON-24", "Monitor 24\"", 310000m, 4.2m, 6);
            var cable = new Producto("HDMI-2", "Cable HDMI 2 m", 9000m, 0.15m, 40);
            var webcam = new Producto("CAM-HD", "Webcam Full HD", 64000m, 0.2m, 8);
            var auricular = new Producto("AUR-01", "Auricular con micrófono", 48000m, 0.3m, 15);
            var hub = new Producto("HUB-7", "Hub USB 7 puertos", 27000m, 0.25m, 3);

            Kit perifericos = new Kit("CMB-PER", "Combo periféricos", 0.10m)
                .Agregar(teclado).Agregar(mouse);
            Kit videollamada = new Kit("CMB-VID", "Combo videollamada", 0.05m)
                .Agregar(webcam).Agregar(auricular);
            Kit homeOffice = new Kit("KIT-HO", "Kit home office", 0.08m)
                .Agregar(perifericos).Agregar(monitor).Agregar(cable, 2).Agregar(videollamada);
            Kit aula = new Kit("KIT-AULA", "Kit aula (3 puestos)", 0.12m)
                .Agregar(homeOffice, 3).Agregar(hub);

            return new List<ItemCatalogo>
            {
                teclado, mouse, monitor, cable, webcam, auricular, hub,
                perifericos, videollamada, homeOffice, aula
            };
        }
    }
}
