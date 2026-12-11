using PruebasPatrones.P14_Command.Domain;

namespace PruebasPatrones.P14_Command.BLL
{
    // ConcreteCommand: lo contrario de conectar es desconectar
    public class P14_Command_ConectarCommand : P14_Command_IComando
    {
        private readonly P14_Command_SistemaIncendios _sistema;

        public P14_Command_ConectarCommand(P14_Command_SistemaIncendios sistema)
        {
            _sistema = sistema ?? throw new System.ArgumentNullException(nameof(sistema));
        }

        public string Nombre { get { return "Conectar"; } }
        public string Ejecutar() { return _sistema.Conectar(); }
        public string Deshacer() { return _sistema.Desconectar(); }
    }
}
