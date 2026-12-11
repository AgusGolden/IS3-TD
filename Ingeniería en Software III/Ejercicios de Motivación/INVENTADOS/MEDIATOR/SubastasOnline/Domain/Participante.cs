using System;
using System.Collections.Generic;

namespace Domain
{
    public enum TipoAviso
    {
        NuevaOferta,
        Superado,
        Rechazada,
        CierreExtendido,
        Ganaste,
        Perdiste
    }

    /// <summary>
    /// COLLEAGUE: conoce al mediador (para ofertar) y recibe sus avisos.
    /// No tiene referencias a otros participantes.
    /// </summary>
    public abstract class Participante
    {
        private readonly List<string> _bandeja = new List<string>();

        protected Participante(string nombre)
        {
            Nombre = nombre;
        }

        public string Nombre { get; }
        public IReadOnlyList<string> Bandeja => _bandeja;
        protected IMediadorSubasta Sala { get; private set; }

        /// <summary>Lo llama la sala al registrar al participante.</summary>
        public void Unirse(IMediadorSubasta sala) => Sala = sala;

        /// <summary>Lo llama la sala para avisar algo. Cada tipo de participante reacciona a su manera.</summary>
        public void Recibir(TipoAviso tipo, string mensaje, DateTime ahora)
        {
            _bandeja.Add($"{ahora:HH:mm:ss} {tipo}: {mensaje}");
            Reaccionar(tipo, ahora);
        }

        protected virtual void Reaccionar(TipoAviso tipo, DateTime ahora) { }

        /// <summary>Solo los postores ofertan; un observador (el auditor) no.</summary>
        public abstract bool PuedeOfertar { get; }
    }
}
