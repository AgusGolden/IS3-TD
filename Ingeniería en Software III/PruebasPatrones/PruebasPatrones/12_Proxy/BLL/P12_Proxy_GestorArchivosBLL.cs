using PruebasPatrones.P12_Proxy.Domain;
using PruebasPatrones.P12_Proxy.Services;

namespace PruebasPatrones.P12_Proxy.BLL
{
    public class P12_Proxy_GestorArchivosBLL
    {
        public P12_Proxy_IArchivo ObtenerGestorParaUsuario(P12_Proxy_Usuario usuario)
        {
            if (usuario == null) throw new System.ArgumentNullException(nameof(usuario));
            return new P12_Proxy_ArchivoProxy(usuario.Nombre, usuario.Permisos);
        }
    }
}
