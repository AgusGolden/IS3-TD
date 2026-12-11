using Domain.Componentes;

namespace BLL.Builders
{
    /// <summary>
    /// BUILDER (interfaz). Define los PASOS del armado, sin decir qué se obtiene al final.
    /// Cada paso devuelve el builder para encadenar llamadas (interfaz fluida).
    /// </summary>
    public interface IEquipoBuilder
    {
        IEquipoBuilder Reiniciar(string nombre);
        IEquipoBuilder ConProcesador(Procesador procesador);
        IEquipoBuilder ConPlacaMadre(PlacaMadre placa);
        IEquipoBuilder AgregarMemoria(ModuloMemoria modulo, int cantidad = 1);
        IEquipoBuilder AgregarAlmacenamiento(Almacenamiento disco);
        IEquipoBuilder ConPlacaVideo(PlacaVideo placa);
        IEquipoBuilder ConFuente(Fuente fuente);
        IEquipoBuilder ConGabinete(Gabinete gabinete);
    }
}
