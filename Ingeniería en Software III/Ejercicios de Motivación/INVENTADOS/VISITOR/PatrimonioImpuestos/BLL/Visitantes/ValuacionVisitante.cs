using System.Collections.Generic;
using Domain.Bienes;

namespace BLL.Visitantes
{
    /// <summary>CONCRETE VISITOR 1: valúa cada bien en pesos y acumula el total.</summary>
    public class ValuacionVisitante : IVisitanteBien
    {
        private readonly ReglasValuacion _reglas;
        private readonly List<KeyValuePair<Bien, decimal>> _detalle = new List<KeyValuePair<Bien, decimal>>();

        public ValuacionVisitante(ReglasValuacion reglas)
        {
            _reglas = reglas;
        }

        public IReadOnlyList<KeyValuePair<Bien, decimal>> Detalle => _detalle;
        public decimal Total { get; private set; }

        public void Visitar(Inmueble inmueble) => Sumar(inmueble, _reglas.Valor(inmueble));
        public void Visitar(Automotor automotor) => Sumar(automotor, _reglas.Valor(automotor));
        public void Visitar(CuentaBancaria cuenta) => Sumar(cuenta, _reglas.Valor(cuenta));
        public void Visitar(PlazoFijo plazoFijo) => Sumar(plazoFijo, _reglas.Valor(plazoFijo));
        public void Visitar(TenenciaAcciones acciones) => Sumar(acciones, _reglas.Valor(acciones));

        private void Sumar(Bien bien, decimal valor)
        {
            _detalle.Add(new KeyValuePair<Bien, decimal>(bien, valor));
            Total += valor;
        }
    }
}
