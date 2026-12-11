using System;
using System.Collections.Generic;
using Domain;

namespace DAL
{
    public class HistorialNotificacionesMemoria : IHistorialNotificacionesRepository
    {
        private readonly List<RegistroNotificacion> _registros = new List<RegistroNotificacion>();

        public void Agregar(RegistroNotificacion registro)
            => _registros.Add(registro ?? throw new ArgumentNullException(nameof(registro)));

        public IReadOnlyList<RegistroNotificacion> ObtenerTodos() => _registros.AsReadOnly();
    }
}
