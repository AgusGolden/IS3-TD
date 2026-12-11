using System;
using Domain;

namespace BLL
{
    /// <summary>Casos de uso: instalar una alarma con un abono y cambiar de abono.</summary>
    public class AlarmaBLL
    {
        public Alarma Instalar(string sitio, long frecuencia, int timbre, Abono abono)
            => new Alarma(sitio, frecuencia, timbre, EstrategiaDisparoFactory.Crear(abono));

        public void CambiarAbono(Alarma alarma, Abono nuevoAbono)
        {
            if (alarma == null)
                throw new ArgumentNullException(nameof(alarma));
            if (alarma.Abono == nuevoAbono)
                throw new InvalidOperationException($"La alarma de {alarma.Sitio} ya tiene el abono {nuevoAbono}.");

            alarma.CambiarEstrategia(EstrategiaDisparoFactory.Crear(nuevoAbono));
        }
    }
}
