using System;
using PruebasPatrones.P20_State.BLL;

namespace PruebasPatrones.P20_State.UI
{
    public static class P20_State_DemoState
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 20. STATE (Comportamiento) ===");
            var bll = new P20_State_OrdenBLL();

            // Las MISMAS llamadas (Avanzar / Cancelar) dan resultados distintos según el estado actual
            bll.CrearOrden(101);
            Console.WriteLine("Orden #101 - estado inicial: " + bll.EstadoDe(101));
            Console.WriteLine(bll.AvanzarEtapa(101));      // Pendiente -> En Proceso
            Console.WriteLine(bll.IntentarCancelar(101));  // En Proceso: no se permite
            Console.WriteLine(bll.AvanzarEtapa(101));      // En Proceso -> Finalizada
            Console.WriteLine(bll.AvanzarEtapa(101));      // Finalizada: no hay más etapas
            Console.WriteLine("Orden #101 - estado final: " + bll.EstadoDe(101));

            bll.CrearOrden(102);
            Console.WriteLine(bll.IntentarCancelar(102));  // Pendiente -> Cancelada
            Console.WriteLine(bll.AvanzarEtapa(102));      // Cancelada: no puede avanzar
            Console.WriteLine("Orden #102 - estado final: " + bll.EstadoDe(102));
        }
    }
}
