using System;
using Domain;

namespace BLL.Comandos
{
    public class ConectarComando : IComando
    {
        private readonly ISistemaContraIncendios _sistema;

        public ConectarComando(ISistemaContraIncendios sistema)
        {
            _sistema = sistema ?? throw new ArgumentNullException(nameof(sistema));
        }

        public string Descripcion => "Conectar sistema";

        public void Ejecutar() => _sistema.Conectar();

        public void Deshacer() => _sistema.Desconectar();
    }
}
