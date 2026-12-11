using PruebasPatrones.P07_Bridge.Services;

namespace PruebasPatrones.P07_Bridge.BLL
{
    public class P07_Bridge_MensajeAlerta : P07_Bridge_MensajeBase
    {
        public P07_Bridge_MensajeAlerta(P07_Bridge_ICanalEnvio canal) : base(canal) { }
    
        public override void Despachar(string contenido)
        {
            Canal.Enviar("¡ALERTA URGENTE!", contenido.ToUpper());
        }
    }
}
