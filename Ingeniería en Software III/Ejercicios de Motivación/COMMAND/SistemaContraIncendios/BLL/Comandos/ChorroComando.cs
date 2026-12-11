using System;
using Domain;

namespace BLL.Comandos
{
    /// <summary>
    /// Base de los tres chorros. Centraliza la regla común (el sistema tiene que
    /// estar conectado) y el deshacer (cortar el agua). Cada subclase solo dice
    /// qué chorro lanza.
    /// </summary>
    public abstract class ChorroComando : IComando
    {
        protected ChorroComando(ISistemaContraIncendios sistema)
        {
            Sistema = sistema ?? throw new ArgumentNullException(nameof(sistema));
        }

        protected ISistemaContraIncendios Sistema { get; }

        public abstract string Descripcion { get; }

        public void Ejecutar()
        {
            if (!Sistema.Conectado)
                throw new InvalidOperationException($"No se puede ejecutar \"{Descripcion}\": el sistema está desconectado.");

            Lanzar();
        }

        public void Deshacer() => Sistema.CortarAgua();

        protected abstract void Lanzar();
    }
}
