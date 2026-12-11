using Domain;

namespace BLL.Estrategias
{
    /// <summary>Abono Plus: se comunica telefónicamente con la central de alarmas.</summary>
    public class DisparoLlamadaCentral : IEstrategiaDisparo
    {
        public Abono Abono => Abono.Plus;

        public string Disparar(Alarma alarma, Sensor origen)
            => $"Llamando a la central: evento en {alarma.Sitio}, sensor \"{origen.Ubicacion}\".";
    }
}
