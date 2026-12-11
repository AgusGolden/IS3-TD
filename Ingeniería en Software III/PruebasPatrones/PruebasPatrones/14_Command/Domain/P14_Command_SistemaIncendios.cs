namespace PruebasPatrones.P14_Command.Domain
{
    // Receiver: es quien sabe hacer el trabajo real. No sabe nada de comandos ni de botones.
    public class P14_Command_SistemaIncendios
    {
        public bool Conectado { get; private set; }
        public string ModoChorro { get; private set; }

        public string Conectar()
        {
            Conectado = true;
            return "[Sistema Incendios] Sistema CONECTADO y presurizado.";
        }

        public string Desconectar()
        {
            Conectado = false;
            ModoChorro = null;
            return "[Sistema Incendios] Sistema DESCONECTADO.";
        }

        public string ActivarChorro(string tipo, string detalle)
        {
            if (!Conectado)
                return "[Sistema Incendios] No se puede lanzar agua: el sistema está desconectado.";

            ModoChorro = tipo;
            return $"[Sistema Incendios] Activando {tipo}: {detalle}";
        }

        // Usado al deshacer: vuelve al modo de chorro anterior (o lo apaga si no había ninguno)
        public string RestaurarChorro(string modoAnterior)
        {
            ModoChorro = modoAnterior;
            return modoAnterior == null
                ? "[Sistema Incendios] Chorro detenido."
                : $"[Sistema Incendios] Se vuelve a {modoAnterior}.";
        }
    }
}
