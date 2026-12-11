using System;
using System.Text;
using BLL;
using Domain;
using Services;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Único lugar que elige la implementación concreta del equipo.
            // Cuando esté la real, se cambia esta línea y nada más.
            ISistemaContraIncendios sistema = new SistemaContraIncendiosSimulado(Console.WriteLine);
            PanelControl panel = PanelControlFactory.CrearPanelEstandar(sistema);

            Paso("Intento lanzar agua con el sistema desconectado");
            Presionar(panel, BotonPanel.ChorroDirecto);

            Paso("Conecto y pruebo los tres chorros");
            Presionar(panel, BotonPanel.Conectar);
            Presionar(panel, BotonPanel.ChorroDirecto);
            Presionar(panel, BotonPanel.ChorroAtaque);
            Presionar(panel, BotonPanel.ChorroProteccion);

            Paso("Deshago el último comando");
            panel.DeshacerUltimo();

            Paso("Desconecto");
            Presionar(panel, BotonPanel.Desconectar);

            Paso("Historial de comandos ejecutados");
            foreach (string comando in panel.Historial)
                Console.WriteLine($"  - {comando}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Presionar(PanelControl panel, BotonPanel boton)
        {
            try
            {
                panel.Presionar(boton);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  Aviso: {ex.Message}");
            }
        }

        private static void Paso(string titulo)
        {
            Console.WriteLine();
            Console.WriteLine($"> {titulo}");
        }
    }
}
