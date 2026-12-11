using PruebasPatrones.P14_Command.Domain;

namespace PruebasPatrones.P14_Command.BLL
{
    // Base común de los 3 chorros: guarda el modo anterior para poder deshacer
    public abstract class P14_Command_ComandoChorroBase : P14_Command_IComando
    {
        private readonly P14_Command_SistemaIncendios _sistema;
        private string _modoAnterior;

        protected P14_Command_ComandoChorroBase(P14_Command_SistemaIncendios sistema)
        {
            _sistema = sistema ?? throw new System.ArgumentNullException(nameof(sistema));
        }

        public abstract string Nombre { get; }
        protected abstract string Detalle { get; }

        public string Ejecutar()
        {
            _modoAnterior = _sistema.ModoChorro;   // estado necesario para deshacer
            return _sistema.ActivarChorro(Nombre, Detalle);
        }

        public string Deshacer()
        {
            return _sistema.RestaurarChorro(_modoAnterior);
        }
    }
}
