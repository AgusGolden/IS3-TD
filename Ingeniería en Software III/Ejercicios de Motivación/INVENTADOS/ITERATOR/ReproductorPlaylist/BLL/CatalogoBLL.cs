using DAL;
using Domain;
using Domain.Iteradores;

namespace BLL
{
    public class CatalogoBLL
    {
        private readonly CatalogoDAL _dal = new CatalogoDAL();

        public int PaginasLeidas => _dal.PaginasLeidas;

        public IIterador<Cancion> CrearIterador(int tamanioPagina = 50) => new IteradorCatalogo(_dal, tamanioPagina);

        public Cancion Obtener(int id) => _dal.Obtener(id);
    }
}
