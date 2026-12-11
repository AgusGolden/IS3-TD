using System.Collections.Generic;

namespace PruebasPatrones.P24_Repository.Domain
{
    // Repository (contrato): la BLL pide y guarda productos como si fueran una colección en memoria.
    // Vive en Domain para que la BLL dependa de él sin conocer la DAL.
    public interface P24_Repository_IProductoRepository
    {
        void Agregar(P24_Repository_Producto producto);
        P24_Repository_Producto BuscarPorId(int id);          // null si no existe
        IList<P24_Repository_Producto> ListarTodos();
        void Actualizar(P24_Repository_Producto producto);
        bool Eliminar(int id);
    }
}
