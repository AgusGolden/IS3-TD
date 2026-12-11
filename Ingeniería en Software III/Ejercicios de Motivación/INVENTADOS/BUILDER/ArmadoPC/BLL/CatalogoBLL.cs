using DAL;
using Domain.Componentes;

namespace BLL
{
    /// <summary>Acceso al catálogo para los armados a medida (la UI no conoce la DAL).</summary>
    public class CatalogoBLL
    {
        private readonly CatalogoDAL _dal = new CatalogoDAL();

        public T Obtener<T>(string codigo) where T : Componente => _dal.Obtener<T>(codigo);
    }
}
