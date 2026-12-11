using System;
using System.Collections.Generic;
using Domain;

namespace DAL
{
    public class CodigoRecuperacionMemoria : ICodigoRecuperacionRepository
    {
        private readonly Dictionary<string, CodigoRecuperacion> _codigos =
            new Dictionary<string, CodigoRecuperacion>(StringComparer.OrdinalIgnoreCase);

        public void Guardar(CodigoRecuperacion codigo)
        {
            if (codigo == null)
                throw new ArgumentNullException(nameof(codigo));
            _codigos[codigo.Email] = codigo;
        }

        public CodigoRecuperacion Obtener(string email)
            => email != null && _codigos.TryGetValue(email, out CodigoRecuperacion codigo) ? codigo : null;

        public void Eliminar(string email)
        {
            if (email != null)
                _codigos.Remove(email);
        }
    }
}
