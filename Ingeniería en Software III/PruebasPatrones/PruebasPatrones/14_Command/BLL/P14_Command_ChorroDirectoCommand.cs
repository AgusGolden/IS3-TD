using PruebasPatrones.P14_Command.Domain;

namespace PruebasPatrones.P14_Command.BLL
{
    // ConcreteCommand
    public class P14_Command_ChorroDirectoCommand : P14_Command_ComandoChorroBase
    {
        public P14_Command_ChorroDirectoCommand(P14_Command_SistemaIncendios sistema) : base(sistema) { }

        public override string Nombre { get { return "Chorro Directo"; } }
        protected override string Detalle { get { return "salida del tamaño de la manguera."; } }
    }
}
