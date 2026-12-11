using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Log
    {
        public DateTime Fecha { get; set; } = DateTime.Now;
        public bool Conectado { get; set; }
        public int Carga { get; set; }
        public int TiempoCarga { get; set; }
        public int TiempoUso { get; set; }

        public override string ToString()
        {
            string texto = $"[{Fecha}]\nEstado batería:\n";
            texto += $"\tConectado: {(Conectado ? "Sí" : "No")}\n";
            texto += $"\tCarga: {Carga}%\n";

            if (Conectado && Carga < 100)
            {
                texto += $"\tTiempo de carga: {TiempoCarga} minutos\n";
            }
            else if (!Conectado)
            {
                texto += $"\tTiempo de uso: {TiempoUso} minutos\n";
            }

            texto += "\n\n";
            
            return texto;
        }
    }
}
