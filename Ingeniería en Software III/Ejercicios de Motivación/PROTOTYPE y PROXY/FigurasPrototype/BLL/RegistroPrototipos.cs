using System;
using System.Collections.Generic;
using Domain;

namespace BLL
{
    /// <summary>
    /// Catálogo de figuras modelo ("prototype registry"). Se piden por nombre
    /// y se entrega siempre un clon: el modelo guardado nunca se modifica.
    /// </summary>
    public class RegistroPrototipos
    {
        private readonly Dictionary<string, Figura> _prototipos =
            new Dictionary<string, Figura>(StringComparer.OrdinalIgnoreCase);

        public void Registrar(string nombre, Figura prototipo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
            if (prototipo == null)
                throw new ArgumentNullException(nameof(prototipo));

            // Se guarda una copia para que nadie de afuera pueda alterar el modelo.
            _prototipos[nombre] = prototipo.Clonar();
        }

        public Figura Crear(string nombre)
        {
            if (!_prototipos.TryGetValue(nombre, out Figura prototipo))
                throw new KeyNotFoundException($"No hay un prototipo registrado como \"{nombre}\".");

            return prototipo.Clonar();
        }

        public IEnumerable<string> Nombres => _prototipos.Keys;
    }
}
