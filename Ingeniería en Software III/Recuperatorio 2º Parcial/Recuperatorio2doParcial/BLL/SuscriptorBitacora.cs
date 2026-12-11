using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using System.IO;
using System.Configuration;

namespace BLL
{
    public class SuscriptorBitacora : ISuscriptor
    {
        private readonly string rutaBitacora;

        public SuscriptorBitacora()
        {
            rutaBitacora = ConfigurationManager.AppSettings["File"];

            if (string.IsNullOrEmpty(rutaBitacora))
                throw new Exception("No se encontró la clave 'File' en el archivo de configuración.");
        }

        public void Notificar(bool conectado, int carga, int tiempoCarga, int tiempoUso)
        {
            string mensaje = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n"+
                             $"Conectado: {(conectado ? "Sí" : "No")}\nCarga: {carga}%\n" +
                             $"TiempoCarga: {tiempoCarga}\nTiempoUso: {tiempoUso}\n";

            try
            {
                File.AppendAllText(rutaBitacora, mensaje + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR al escribir en bitácora]: {ex.Message}");
            }
        }
    }
}