using System;
using BLL.Builders;
using DAL;
using Domain.Componentes;

namespace BLL
{
    /// <summary>
    /// DIRECTOR. Conoce las "recetas" de los equipos estándar: qué pasos y con qué piezas.
    /// No sabe si el resultado es una PC o un presupuesto: eso lo decide el builder que recibe.
    /// </summary>
    public class ArmadorDeEquipos
    {
        private readonly CatalogoDAL _catalogo = new CatalogoDAL();

        public void ArmarOficina(IEquipoBuilder builder)
        {
            Requerir(builder)
                .Reiniciar("PC Oficina")
                .ConProcesador(_catalogo.Obtener<Procesador>("CPU-R5"))   // con gráfica integrada
                .ConPlacaMadre(_catalogo.Obtener<PlacaMadre>("MB-A620"))
                .AgregarMemoria(_catalogo.Obtener<ModuloMemoria>("RAM-D5-16"))
                .AgregarAlmacenamiento(_catalogo.Obtener<Almacenamiento>("SSD-500"))
                .ConFuente(_catalogo.Obtener<Fuente>("PSU-450"))
                .ConGabinete(_catalogo.Obtener<Gabinete>("CASE-MINI"));
        }

        public void ArmarGamer(IEquipoBuilder builder)
        {
            Requerir(builder)
                .Reiniciar("PC Gamer")
                .ConProcesador(_catalogo.Obtener<Procesador>("CPU-R7"))
                .ConPlacaMadre(_catalogo.Obtener<PlacaMadre>("MB-X870"))
                .AgregarMemoria(_catalogo.Obtener<ModuloMemoria>("RAM-D5-16"), 2)
                .AgregarAlmacenamiento(_catalogo.Obtener<Almacenamiento>("SSD-2T"))
                .ConPlacaVideo(_catalogo.Obtener<PlacaVideo>("GPU-4060"))
                .ConFuente(_catalogo.Obtener<Fuente>("PSU-650"))
                .ConGabinete(_catalogo.Obtener<Gabinete>("CASE-ATX"));
        }

        public void ArmarWorkstation(IEquipoBuilder builder)
        {
            Requerir(builder)
                .Reiniciar("Workstation de render")
                .ConProcesador(_catalogo.Obtener<Procesador>("CPU-R7"))
                .ConPlacaMadre(_catalogo.Obtener<PlacaMadre>("MB-X870"))
                .AgregarMemoria(_catalogo.Obtener<ModuloMemoria>("RAM-D5-32"), 4)
                .AgregarAlmacenamiento(_catalogo.Obtener<Almacenamiento>("SSD-2T"))
                .AgregarAlmacenamiento(_catalogo.Obtener<Almacenamiento>("HDD-4T"))
                .AgregarAlmacenamiento(_catalogo.Obtener<Almacenamiento>("HDD-4T"))
                .ConPlacaVideo(_catalogo.Obtener<PlacaVideo>("GPU-4080"))
                .ConFuente(_catalogo.Obtener<Fuente>("PSU-850"))
                .ConGabinete(_catalogo.Obtener<Gabinete>("CASE-ATX"));
        }

        private static IEquipoBuilder Requerir(IEquipoBuilder builder)
            => builder ?? throw new ArgumentNullException(nameof(builder));
    }
}
