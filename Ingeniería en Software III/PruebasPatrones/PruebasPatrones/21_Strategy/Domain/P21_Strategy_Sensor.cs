namespace PruebasPatrones.P21_Strategy.Domain
{
    public class P21_Strategy_Sensor
    {
        public string DetectarMovimiento(P21_Strategy_Alarma alarma)
        {
            if (alarma == null) throw new System.ArgumentNullException(nameof(alarma));
            return alarma.Disparar();
        }
    }
}
