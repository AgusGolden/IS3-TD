using System;
using PruebasPatrones.P17_Mediator.BLL;
using PruebasPatrones.P17_Mediator.Domain;

namespace PruebasPatrones.P17_Mediator.UI
{
    public static class P17_Mediator_DemoMediator
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 17. MEDIATOR (Comportamiento) ===");
    
            var sala = new P17_Mediator_SalaChatMediator();
            var u1 = new P17_Mediator_UsuarioChat("Mateo", sala);
            var u2 = new P17_Mediator_UsuarioChat("Sofía", sala);
            var u3 = new P17_Mediator_UsuarioChat("Lucas", sala);
    
            sala.RegistrarUsuario(u1);
            sala.RegistrarUsuario(u2);
            sala.RegistrarUsuario(u3);
    
            // Ningún usuario tiene referencia a los otros; todo pasa por el mediador
            foreach (string linea in u1.Enviar("¡Hola equipo!"))
                Console.WriteLine(linea);
        }
    }
}
