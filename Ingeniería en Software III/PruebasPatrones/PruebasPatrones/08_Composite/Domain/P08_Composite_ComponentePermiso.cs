using System;
using System.Collections.Generic;

namespace PruebasPatrones.P08_Composite.Domain
{
    // Component: interfaz uniforme para hojas y compuestos
    public abstract class P08_Composite_ComponentePermiso
    {
        public string Nombre { get; protected set; }
    
        protected P08_Composite_ComponentePermiso(string nombre)
        {
            Nombre = nombre;
        }
    
        public abstract bool TienePermiso(string nombrePatente);
        public abstract string Mostrar(int nivel = 0);
    }
}
