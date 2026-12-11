using BLL.Comandos;
using Domain;

namespace BLL
{
    /// <summary>
    /// Arma el panel estándar: crea un comando por acción y lo asigna a su botón.
    /// Así la UI no tiene que conocer las clases concretas de comandos.
    /// </summary>
    public static class PanelControlFactory
    {
        public static PanelControl CrearPanelEstandar(ISistemaContraIncendios sistema)
        {
            var panel = new PanelControl();
            panel.AsignarComando(BotonPanel.Conectar, new ConectarComando(sistema));
            panel.AsignarComando(BotonPanel.Desconectar, new DesconectarComando(sistema));
            panel.AsignarComando(BotonPanel.ChorroDirecto, new ChorroDirectoComando(sistema));
            panel.AsignarComando(BotonPanel.ChorroAtaque, new ChorroAtaqueComando(sistema));
            panel.AsignarComando(BotonPanel.ChorroProteccion, new ChorroProteccionComando(sistema));
            return panel;
        }
    }
}
