using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Domain
{
    public class Bateria
    {
        private bool conectado;
        private int carga;
        private List<ISuscriptor> suscriptores;

        public Bateria()
        {
            suscriptores = new List<ISuscriptor>();
            carga = 0;
            conectado = false;
        }

        public int TiempoCarga
        {
            get
            {
                if (carga >= 100) return 0;
                int restante = 100 - carga;
                return restante * 1; // 1 minuto por %
            }
        }

        public int TiempoUso
        {
            get
            {
                if (conectado || carga == 0) return 0;
                return carga * 2; // 2 minutos por %
            }
        }

        public void AgregarSuscriptor(ISuscriptor suscriptor)
        {
            suscriptores.Add(suscriptor);
        }

        public void CambiarEstadoConexion(bool nuevoEstado)
        {
            if (conectado != nuevoEstado)
            {
                conectado = nuevoEstado;
                NotificarSuscriptores();
            }
        }

        public void ModificarCarga(int nuevaCarga)
        {
            if (nuevaCarga < 0 || nuevaCarga > 100)
                throw new ArgumentException("La carga debe estar entre 0 y 100.");

            carga = nuevaCarga;
            NotificarSuscriptores();
        }

        private void NotificarSuscriptores()
        {
            foreach (var suscriptor in suscriptores)
            {
                suscriptor.Notificar(conectado, carga, TiempoCarga, TiempoUso);
            }
        }
    }
}