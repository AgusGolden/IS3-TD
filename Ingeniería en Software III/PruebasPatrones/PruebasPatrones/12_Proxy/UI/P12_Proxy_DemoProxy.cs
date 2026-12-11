using System;
using PruebasPatrones.P12_Proxy.BLL;
using PruebasPatrones.P12_Proxy.Domain;
using PruebasPatrones.P12_Proxy.Services;

namespace PruebasPatrones.P12_Proxy.UI
{
    public static class P12_Proxy_DemoProxy
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 12. PROXY (Estructural) ===");
    
            var bll = new P12_Proxy_GestorArchivosBLL();
    
            var lector = new P12_Proxy_Usuario("Juan (Invitado)", "LEER");
            var admin = new P12_Proxy_Usuario("Ana (Admin)", "LEER", "ESCRIBIR", "ELIMINAR");
    
            P12_Proxy_IArchivo archivoJuan = bll.ObtenerGestorParaUsuario(lector);
            archivoJuan.Leer("contrato.pdf");
            archivoJuan.Eliminar("contrato.pdf");
    
            Console.WriteLine("-- Usuario Admin --");
            P12_Proxy_IArchivo archivoAna = bll.ObtenerGestorParaUsuario(admin);
            archivoAna.Escribir("contrato.pdf", "Anexo 1");
            archivoAna.Eliminar("contrato.pdf");
        }
    }
}
