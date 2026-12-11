using System;
using System.Collections.Generic;

namespace PruebasPatrones.P08_Composite.Domain
{
    // Composite (Compuesto): agrupa patentes u otras familias
    public class P08_Composite_Familia : P08_Composite_ComponentePermiso
    {
        private readonly List<P08_Composite_ComponentePermiso> _hijos = new List<P08_Composite_ComponentePermiso>();

        public P08_Composite_Familia(string nombre) : base(nombre) { }

        public void Agregar(P08_Composite_ComponentePermiso componente)
        {
            if (componente == null) throw new ArgumentNullException(nameof(componente));
            if (componente == this) throw new InvalidOperationException("Una familia no puede contenerse a sí misma.");
            if (!_hijos.Contains(componente))
                _hijos.Add(componente);
        }

        public void Quitar(P08_Composite_ComponentePermiso componente)
        {
            _hijos.Remove(componente);
        }

        // Delega en cada hijo: no le importa si el hijo es una Patente o otra Familia
        public override bool TienePermiso(string nombrePatente)
        {
            foreach (P08_Composite_ComponentePermiso hijo in _hijos)
            {
                if (hijo.TienePermiso(nombrePatente))
                    return true;
            }
            return false;
        }

        public override string Mostrar(int nivel = 0)
        {
            var lineas = new List<string> { new string(' ', nivel * 2) + "+ Familia: " + Nombre };
            foreach (P08_Composite_ComponentePermiso hijo in _hijos)
            {
                lineas.Add(hijo.Mostrar(nivel + 1));
            }
            return string.Join(Environment.NewLine, lineas);
        }
    }
}
