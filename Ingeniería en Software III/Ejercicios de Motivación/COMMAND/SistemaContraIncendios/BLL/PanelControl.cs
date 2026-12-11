using System;
using System.Collections.Generic;
using System.Linq;
using BLL.Comandos;

namespace BLL
{
    /// <summary>
    /// Invoker del patrón Command. Cada botón tiene un comando asignado; el panel
    /// no sabe qué hace cada uno ni conoce al sistema contra incendios.
    /// Guarda el historial para poder deshacer.
    /// </summary>
    public class PanelControl
    {
        private readonly Dictionary<BotonPanel, IComando> _botones = new Dictionary<BotonPanel, IComando>();
        private readonly Stack<IComando> _historial = new Stack<IComando>();

        public void AsignarComando(BotonPanel boton, IComando comando)
        {
            _botones[boton] = comando ?? throw new ArgumentNullException(nameof(comando));
        }

        public void Presionar(BotonPanel boton)
        {
            if (!_botones.TryGetValue(boton, out IComando comando))
                throw new InvalidOperationException($"El botón {boton} no tiene un comando asignado.");

            comando.Ejecutar();          // si falla, no entra al historial
            _historial.Push(comando);
        }

        /// <summary>Deshace el último comando ejecutado. Devuelve false si no hay nada para deshacer.</summary>
        public bool DeshacerUltimo()
        {
            if (_historial.Count == 0)
                return false;

            _historial.Pop().Deshacer();
            return true;
        }

        /// <summary>Comandos ejecutados, del más viejo al más nuevo.</summary>
        public IReadOnlyList<string> Historial => _historial.Reverse().Select(c => c.Descripcion).ToList();
    }
}
