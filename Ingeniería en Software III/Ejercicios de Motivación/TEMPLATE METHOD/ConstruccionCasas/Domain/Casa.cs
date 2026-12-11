using System;
using System.Collections.Generic;

namespace Domain
{
    /// <summary>El resultado de la obra: la casa terminada con el registro de sus etapas.</summary>
    public class Casa
    {
        private readonly List<Etapa> _etapas = new List<Etapa>();

        public Casa(string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                throw new ArgumentException("El tipo de casa es obligatorio.", nameof(tipo));

            Tipo = tipo;
        }

        public string Tipo { get; }

        public IReadOnlyList<Etapa> Etapas => _etapas;

        public void RegistrarEtapa(string nombre, string detalle)
            => _etapas.Add(new Etapa(_etapas.Count + 1, nombre, detalle, realizada: true));

        public void RegistrarEtapaOmitida(string nombre)
            => _etapas.Add(new Etapa(_etapas.Count + 1, nombre, "(no lleva)", realizada: false));
    }
}
