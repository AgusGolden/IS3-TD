using System;
using Domain;

namespace Services
{
    /// <summary>
    /// Implementación provisoria del receiver mientras no exista la del equipo real.
    /// No escribe en consola: informa cada acción por el callback que recibe,
    /// y quien la crea decide dónde mostrarla.
    /// </summary>
    public class SistemaContraIncendiosSimulado : ISistemaContraIncendios
    {
        private readonly Action<string> _informar;
        private bool _aguaSaliendo;

        public SistemaContraIncendiosSimulado(Action<string> informar)
        {
            _informar = informar ?? throw new ArgumentNullException(nameof(informar));
        }

        public bool Conectado { get; private set; }

        public void Conectar()
        {
            Conectado = true;
            _informar("[Equipo] Sistema conectado.");
        }

        public void Desconectar()
        {
            Conectado = false;
            _informar("[Equipo] Sistema desconectado.");
        }

        public void LanzarChorroDirecto() => Lanzar("chorro directo (del tamaño de la manguera)");

        public void LanzarChorroAtaque() => Lanzar("chorro de ataque (a 45 grados)");

        public void LanzarChorroProteccion() => Lanzar("chorro de protección (en abanico)");

        public void CortarAgua()
        {
            if (!_aguaSaliendo)
                return;

            _aguaSaliendo = false;
            _informar("[Equipo] Agua cortada.");
        }

        private void Lanzar(string tipo)
        {
            _aguaSaliendo = true;
            _informar($"[Equipo] Saliendo agua: {tipo}.");
        }
    }
}
