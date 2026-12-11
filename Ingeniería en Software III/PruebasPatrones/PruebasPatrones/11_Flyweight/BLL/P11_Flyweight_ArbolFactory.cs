using System.Collections.Generic;
using PruebasPatrones.P11_Flyweight.Domain;

namespace PruebasPatrones.P11_Flyweight.BLL
{
    // FlyweightFactory: reutiliza instancias ya creadas de P11_Flyweight_TipoArbol
    public class P11_Flyweight_ArbolFactory
    {
        private readonly Dictionary<System.Tuple<string, string, string>, P11_Flyweight_TipoArbol> _cacheTipos =
            new Dictionary<System.Tuple<string, string, string>, P11_Flyweight_TipoArbol>();
    
        public P11_Flyweight_TipoArbol ObtenerTipoArbol(string especie, string color, string textura)
        {
            if (string.IsNullOrWhiteSpace(especie)) throw new System.ArgumentException("La especie es obligatoria.", nameof(especie));
            if (string.IsNullOrWhiteSpace(color)) throw new System.ArgumentException("El color es obligatorio.", nameof(color));
            if (string.IsNullOrWhiteSpace(textura)) throw new System.ArgumentException("La textura es obligatoria.", nameof(textura));
            var clave = System.Tuple.Create(especie, color, textura);
            P11_Flyweight_TipoArbol tipo;
            if (!_cacheTipos.TryGetValue(clave, out tipo))
            {
                tipo = new P11_Flyweight_TipoArbol(especie, color, textura);
                _cacheTipos.Add(clave, tipo);
            }
            return tipo;
        }
    
        public int CantidadTiposEnMemoria
        {
            get { return _cacheTipos.Count; }
        }
    }
}
