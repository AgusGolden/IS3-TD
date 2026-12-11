using PruebasPatrones.P07_Bridge.Services;

namespace PruebasPatrones.P07_Bridge.BLL
{
    // Abstraction: contiene una referencia (el puente) a P07_Bridge_ICanalEnvio (dimensión 1)
    public abstract class P07_Bridge_MensajeBase
    {
        protected readonly P07_Bridge_ICanalEnvio Canal;
    
        protected P07_Bridge_MensajeBase(P07_Bridge_ICanalEnvio canal)
        {
            Canal = canal ?? throw new System.ArgumentNullException(nameof(canal));
        }
    
        public abstract void Despachar(string contenido);
    }
}
