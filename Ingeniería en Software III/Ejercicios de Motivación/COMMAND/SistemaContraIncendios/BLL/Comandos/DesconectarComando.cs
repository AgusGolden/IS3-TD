using System;
using Domain;

namespace BLL.Comandos
{
    public class DesconectarComando : IComando
    {
        private readonly ISistemaContraIncendios _sistema;

        public DesconectarComando(ISistemaContraIncendios sistema)
        {
            _sistema = sistema ?? throw new ArgumentNullException(nameof(sistema));
        }

        public string Descripcion => "Desconectar sistema";

        /// <summary>Regla de negocio: nunca se desconecta con agua saliendo.</summary>
        public void Ejecutar()
        {
            _sistema.CortarAgua();
            _sistema.Desconectar();
        }

        public void Deshacer() => _sistema.Conectar();
    }
}
