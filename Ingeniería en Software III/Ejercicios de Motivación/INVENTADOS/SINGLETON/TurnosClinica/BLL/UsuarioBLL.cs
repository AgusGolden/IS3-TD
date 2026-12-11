using Domain;
using DAL;
using Services.Seguridad;

namespace BLL
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL _dal = new UsuarioDAL();

        public void Registrar(string nombreUsuario, string nombreCompleto, Rol rol, string clave)
            => _dal.Insertar(new Usuario(nombreUsuario, nombreCompleto, rol, CryptoManager.Hash(clave)));
    }
}
