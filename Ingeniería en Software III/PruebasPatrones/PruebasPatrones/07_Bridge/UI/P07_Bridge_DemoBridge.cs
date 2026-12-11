using System;
using PruebasPatrones.P07_Bridge.BLL;
using PruebasPatrones.P07_Bridge.Services;

namespace PruebasPatrones.P07_Bridge.UI
{
    public static class P07_Bridge_DemoBridge
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 07. BRIDGE (Estructural) ===");
    
            P07_Bridge_MensajeBase alertaPorSms = new P07_Bridge_MensajeAlerta(new P07_Bridge_CanalSms());
            P07_Bridge_MensajeBase alertaPorEmail = new P07_Bridge_MensajeAlerta(new P07_Bridge_CanalEmail());
            P07_Bridge_MensajeBase informePorEmail = new P07_Bridge_MensajeInforme(new P07_Bridge_CanalEmail());
    
            alertaPorSms.Despachar("Servidor caído");
            alertaPorEmail.Despachar("Disco al 95%");
            informePorEmail.Despachar("Se completaron 12 reparaciones hoy.");
        }
    }
}
