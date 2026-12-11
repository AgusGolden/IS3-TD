using System.Collections.Generic;
using PruebasPatrones.P05_Prototype.Domain;

namespace PruebasPatrones.P05_Prototype.BLL
{
    public class P05_Prototype_CatalogoFiguras
    {
        private readonly Dictionary<string, P05_Prototype_Figura> _prototipos = new Dictionary<string, P05_Prototype_Figura>();
    
        public void Registrar(string clave, P05_Prototype_Figura prototipo)
        {
            if (string.IsNullOrWhiteSpace(clave)) throw new System.ArgumentException("La clave es obligatoria.", nameof(clave));
            if (prototipo == null) throw new System.ArgumentNullException(nameof(prototipo));
            _prototipos[clave] = prototipo;
        }
    
        public P05_Prototype_Figura Duplicar(string clave)
        {
            // Clona sin conocer la clase concreta
            if (string.IsNullOrWhiteSpace(clave)) throw new System.ArgumentException("La clave es obligatoria.", nameof(clave));
            P05_Prototype_Figura prototipo;
            if (!_prototipos.TryGetValue(clave, out prototipo))
                throw new System.Collections.Generic.KeyNotFoundException("No existe un prototipo registrado con la clave '" + clave + "'.");
            return prototipo.Clonar();
        }
    }
}
