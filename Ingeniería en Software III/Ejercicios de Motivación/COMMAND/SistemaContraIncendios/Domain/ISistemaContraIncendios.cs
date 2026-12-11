namespace Domain
{
    /// <summary>
    /// Receiver del patrón Command: el equipo que realmente hace el trabajo.
    /// Es solo un contrato porque la implementación real todavía no está definida;
    /// cuando exista, se enchufa sin tocar los comandos ni el panel.
    /// </summary>
    public interface ISistemaContraIncendios
    {
        bool Conectado { get; }

        void Conectar();
        void Desconectar();

        /// <summary>Salida del tamaño de la manguera.</summary>
        void LanzarChorroDirecto();

        /// <summary>Salida a 45 grados.</summary>
        void LanzarChorroAtaque();

        /// <summary>Salida en forma de abanico.</summary>
        void LanzarChorroProteccion();

        void CortarAgua();
    }
}
