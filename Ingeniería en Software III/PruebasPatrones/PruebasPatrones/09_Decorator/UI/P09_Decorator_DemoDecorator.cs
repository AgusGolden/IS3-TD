using System;
using PruebasPatrones.P09_Decorator.BLL;
using PruebasPatrones.P09_Decorator.Services;

namespace PruebasPatrones.P09_Decorator.UI
{
    public static class P09_Decorator_DemoDecorator
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 09. DECORATOR (Estructural) ===");
    
            var bll = new P09_Decorator_NotificacionBLL();
    
            // 1. Envío base sin extras
            P09_Decorator_INotificador simple = new P09_Decorator_NotificadorEmail();
            bll.RestablecerPassword("usuario@mail.com", "482910", simple);
    
            Console.WriteLine("-- Con decoradores apilados (Prioridad + Base64 + Historial) --");
            // 2. Envolvemos dinámicamente sin modificar P09_Decorator_NotificadorEmail
            P09_Decorator_INotificador completo = new P09_Decorator_HistorialDecorator(
                                        new P09_Decorator_CodificacionBase64Decorator(
                                            new P09_Decorator_PrioridadAltaDecorator(
                                                new P09_Decorator_NotificadorEmail())));
            bll.RestablecerPassword("admin@mail.com", "817264", completo);
        }
    }
}
