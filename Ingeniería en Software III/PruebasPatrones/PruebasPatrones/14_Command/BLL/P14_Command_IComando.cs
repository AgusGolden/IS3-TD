namespace PruebasPatrones.P14_Command.BLL
{
    // Command: toda acción del panel se representa como un objeto con Ejecutar y Deshacer
    public interface P14_Command_IComando
    {
        string Nombre { get; }
        string Ejecutar();
        string Deshacer();
    }
}
