using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Domain.Bienes;

namespace BLL.Visitantes
{
    /// <summary>CONCRETE VISITOR 3: controles de consistencia antes de presentar la declaración.</summary>
    public class ValidadorVisitante : IVisitanteBien
    {
        private static readonly Regex DominioViejo = new Regex(@"^[A-Z]{3}\d{3}$");
        private static readonly Regex DominioMercosur = new Regex(@"^[A-Z]{2}\d{3}[A-Z]{2}$");

        private readonly DateTime _fechaCierre;
        private readonly List<string> _observaciones = new List<string>();

        public ValidadorVisitante(DateTime fechaCierre)
        {
            _fechaCierre = fechaCierre;
        }

        public IReadOnlyList<string> Observaciones => _observaciones;
        public bool Valida => _observaciones.Count == 0;

        public void Visitar(Inmueble inmueble)
        {
            if (string.IsNullOrWhiteSpace(inmueble.Partida))
                Observar(inmueble, "falta la partida inmobiliaria");
            if (inmueble.ValuacionFiscal <= 0)
                Observar(inmueble, "la valuación fiscal debe ser positiva");
        }

        public void Visitar(Automotor automotor)
        {
            if (!DominioViejo.IsMatch(automotor.Dominio) && !DominioMercosur.IsMatch(automotor.Dominio))
                Observar(automotor, $"el dominio '{automotor.Dominio}' no tiene formato AAA999 ni AA999AA");
            if (automotor.Modelo > _fechaCierre.Year)
                Observar(automotor, $"modelo {automotor.Modelo} posterior al período fiscal {_fechaCierre.Year}");
        }

        public void Visitar(CuentaBancaria cuenta)
        {
            if (cuenta.Saldo < 0)
                Observar(cuenta, "saldo negativo");
        }

        public void Visitar(PlazoFijo plazoFijo)
        {
            if (plazoFijo.Constitucion > _fechaCierre)
                Observar(plazoFijo, $"constituido el {plazoFijo.Constitucion:dd/MM/yyyy}, después del cierre: no corresponde declararlo");
            if (plazoFijo.Vencimiento <= plazoFijo.Constitucion)
                Observar(plazoFijo, "vence antes de constituirse");
        }

        public void Visitar(TenenciaAcciones acciones)
        {
            if (acciones.Cotizacion <= 0)
                Observar(acciones, $"la especie {acciones.Especie} no tiene cotización al cierre");
        }

        private void Observar(Bien bien, string texto) => _observaciones.Add($"{bien.Descripcion}: {texto}");
    }
}
