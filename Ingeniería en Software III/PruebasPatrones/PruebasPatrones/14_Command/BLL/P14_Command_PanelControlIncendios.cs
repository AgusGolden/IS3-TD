using System.Collections.Generic;

namespace PruebasPatrones.P14_Command.BLL
{
    // Invoker: ejecuta comandos y guarda el historial. No sabe qué hace cada uno por dentro.
    public class P14_Command_PanelControlIncendios
    {
        private readonly Stack<P14_Command_IComando> _historial = new Stack<P14_Command_IComando>();

        public string PresionarBoton(P14_Command_IComando comando)
        {
            if (comando == null) throw new System.ArgumentNullException(nameof(comando));
            string resultado = comando.Ejecutar();
            _historial.Push(comando);
            return resultado;
        }

        // Gracias a que cada acción es un objeto, se puede deshacer la última sin saber cuál fue
        public string DeshacerUltimo()
        {
            if (_historial.Count == 0)
                return "[Panel] No hay acciones para deshacer.";

            P14_Command_IComando comando = _historial.Pop();
            return $"[Panel] Deshaciendo '{comando.Nombre}': {comando.Deshacer()}";
        }

        public IEnumerable<string> Historial()
        {
            foreach (P14_Command_IComando comando in _historial)
                yield return comando.Nombre;
        }
    }
}
