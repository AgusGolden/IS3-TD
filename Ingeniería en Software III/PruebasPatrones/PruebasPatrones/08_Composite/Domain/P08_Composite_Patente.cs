using System;
using System.Collections.Generic;

namespace PruebasPatrones.P08_Composite.Domain
{
    // Leaf (Hoja): permiso atómico
    public class P08_Composite_Patente : P08_Composite_ComponentePermiso
    {
        public P08_Composite_Patente(string nombre) : base(nombre) { }
    
        public override bool TienePermiso(string nombrePatente)
        {
            return Nombre == nombrePatente;
        }
    
        public override string Mostrar(int nivel = 0)
        {
            return new string(' ', nivel * 2) + "- Patente: " + Nombre;
        }
    }
}
