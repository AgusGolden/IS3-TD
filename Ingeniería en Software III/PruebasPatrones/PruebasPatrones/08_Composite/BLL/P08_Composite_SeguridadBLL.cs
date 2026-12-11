using System;
using PruebasPatrones.P08_Composite.Domain;

namespace PruebasPatrones.P08_Composite.BLL
{
    public class P08_Composite_SeguridadBLL
    {
        public bool VerificarAcceso(P08_Composite_ComponentePermiso perfil, string permisoRequerido)
        {
            if (perfil == null) throw new System.ArgumentNullException(nameof(perfil));
            return perfil.TienePermiso(permisoRequerido);
        }
    }
}
