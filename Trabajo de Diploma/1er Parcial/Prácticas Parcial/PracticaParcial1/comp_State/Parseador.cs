using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_State
{
    public class Parseador
    {
        private IState Estado;
        public string Texto = "";

        public Parseador(IState nEstado) { Estado = nEstado; }

        public void SetEstado(IState nEstado) { Estado = nEstado; }

        public void Ejecutar(string T)
        {
            Texto = T;
            Estado.ManejarSolicitud(this);
        }
    }
}
