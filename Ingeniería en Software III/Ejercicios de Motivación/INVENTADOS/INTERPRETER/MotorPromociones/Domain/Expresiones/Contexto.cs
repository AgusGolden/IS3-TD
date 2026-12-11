using System;
using System.Collections.Generic;

namespace Domain.Expresiones
{
    /// <summary>CONTEXT del Interpreter: los valores de las variables para UNA evaluación.</summary>
    public class Contexto
    {
        private readonly Dictionary<string, object> _variables = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

        public Contexto Con(string nombre, object valor)
        {
            _variables[nombre] = valor;
            return this;
        }

        public object Valor(string nombre)
        {
            if (!_variables.TryGetValue(nombre, out object valor))
                throw new ErrorEvaluacion($"la variable '{nombre}' no tiene valor en este contexto");
            return valor;
        }
    }

    public class ErrorEvaluacion : Exception
    {
        public ErrorEvaluacion(string mensaje) : base(mensaje) { }
    }
}
