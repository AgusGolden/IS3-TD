using PruebasPatrones.P14_Command.Domain;

namespace PruebasPatrones.P14_Command.BLL
{
    // ConcreteCommand: recuerda el chorro activo para restaurarlo si se deshace
    public class P14_Command_DesconectarCommand : P14_Command_IComando
    {
        private readonly P14_Command_SistemaIncendios _sistema;
        private string _modoAnterior;

        public P14_Command_DesconectarCommand(P14_Command_SistemaIncendios sistema)
        {
            _sistema = sistema ?? throw new System.ArgumentNullException(nameof(sistema));
        }

        public string Nombre { get { return "Desconectar"; } }

        public string Ejecutar()
        {
            _modoAnterior = _sistema.ModoChorro;
            return _sistema.Desconectar();
        }

        public string Deshacer()
        {
            string resultado = _sistema.Conectar();
            if (_modoAnterior != null)
                resultado += " " + _sistema.RestaurarChorro(_modoAnterior);
            return resultado;
        }
    }
}
