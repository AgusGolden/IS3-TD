using System;

namespace Domain.Operaciones
{
    /// <summary>
    /// Movimiento registrado. Guarda los identificadores de las cuentas (no los objetos),
    /// como lo haría una tabla: es lo que se persiste y se consulta después.
    /// </summary>
    public abstract class Operacion
    {
        protected Operacion(DateTime fecha)
        {
            Id = Guid.NewGuid();
            Fecha = fecha;
        }

        public Guid Id { get; }
        public DateTime Fecha { get; }

        public abstract string Tipo { get; }

        public abstract bool Involucra(string identificadorCuenta);
    }
}
