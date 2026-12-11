using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace DisplaySwitcher
{
    internal static class Program
    {
        private static readonly string SetDpiPath = @"D:\SetDpi\SetDpi.exe";

        // Flags nativos de conmutación de pantalla de Windows
        private const uint SDC_APPLY = 0x00000080;
        private const uint SDC_TOPOLOGY_INTERNAL = 0x00000001;
        private const uint SDC_TOPOLOGY_EXTEND = 0x00000004;
        private const uint SDC_TOPOLOGY_EXTERNAL = 0x00000008;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SetDisplayConfig(
            uint numPathArrayElements,
            IntPtr pathArray,
            uint numModeInfoArrayElements,
            IntPtr modeInfoArray,
            uint flags);

        static void Main(string[] args)
        {
            string mode = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;

            if (mode == "--solo-segunda")
            {
                // Conmuta directamente a nivel kernel de video a pantalla externa
                // SDC_APPLY | SDC_TOPOLOGY_EXTERNAL apaga la pantalla primaria
                SetDisplayConfig(0, IntPtr.Zero, 0, IntPtr.Zero, SDC_APPLY | SDC_TOPOLOGY_EXTERNAL);

                Thread.Sleep(2000);

                // Al quedar una sola pantalla activa, Windows siempre le asigna el índice 1
                RunProcess(SetDpiPath, "1 150");
            }
            else if (mode == "--ampliar")
            {
                // Conmuta a modo extendido (enciende ambas pantallas)
                SetDisplayConfig(0, IntPtr.Zero, 0, IntPtr.Zero, SDC_APPLY | SDC_TOPOLOGY_EXTEND);

                Thread.Sleep(2500);

                // En tus capturas, tu pantalla principal (1440p) usa 125%
                RunProcess(SetDpiPath, "1 125");

                // Y la segunda pantalla (1080p) usa 100%
                RunProcess(SetDpiPath, "2 100");
                RunProcess(SetDpiPath, "3 100"); // Por si Windows le asignó índice 3 (según el cuadro gris de tu captura)
            }
        }

        private static void RunProcess(string fileName, string arguments)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                using (var proc = Process.Start(psi))
                {
                    proc?.WaitForExit(3000);
                }
            }
            catch
            {
            }
        }
    }
}