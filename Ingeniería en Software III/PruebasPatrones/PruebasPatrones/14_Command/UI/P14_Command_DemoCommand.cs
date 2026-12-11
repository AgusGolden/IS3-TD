using System;
using PruebasPatrones.P14_Command.BLL;
using PruebasPatrones.P14_Command.Domain;

namespace PruebasPatrones.P14_Command.UI
{
    public static class P14_Command_DemoCommand
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 14. COMMAND (Comportamiento) ===");

            var sistema = new P14_Command_SistemaIncendios();       // Receiver
            var panel = new P14_Command_PanelControlIncendios();    // Invoker

            // El cliente arma los comandos (objetos) y se los da al panel para que los ejecute
            Console.WriteLine(panel.PresionarBoton(new P14_Command_ConectarCommand(sistema)));
            Console.WriteLine(panel.PresionarBoton(new P14_Command_ChorroDirectoCommand(sistema)));
            Console.WriteLine(panel.PresionarBoton(new P14_Command_ChorroAtaqueCommand(sistema)));
            Console.WriteLine(panel.PresionarBoton(new P14_Command_ChorroProteccionCommand(sistema)));

            Console.WriteLine("Historial (del más reciente al más viejo): " + string.Join(" <- ", panel.Historial()));

            Console.WriteLine("-- Deshacer dos veces --");
            Console.WriteLine(panel.DeshacerUltimo());   // vuelve a Chorro de Ataque
            Console.WriteLine(panel.DeshacerUltimo());   // vuelve a Chorro Directo
            Console.WriteLine("Modo actual: " + sistema.ModoChorro);

            Console.WriteLine("-- Desconectar y deshacer --");
            Console.WriteLine(panel.PresionarBoton(new P14_Command_DesconectarCommand(sistema)));
            Console.WriteLine(panel.DeshacerUltimo());   // reconecta y restaura el chorro
        }
    }
}
