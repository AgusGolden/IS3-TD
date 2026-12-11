using System;

namespace Domain
{
    /// <summary>
    /// Prototype. Cualquier figura sabe clonarse a sí misma, así quien duplica
    /// no necesita conocer la clase concreta (Circulo, Rectangulo, ...).
    ///
    /// No se usa ICloneable de .NET: su Clone() devuelve object y no aclara
    /// si la copia es superficial o profunda.
    /// </summary>
    public abstract class Figura
    {
        protected Figura(Punto posicion, string color)
        {
            Posicion = posicion ?? throw new ArgumentNullException(nameof(posicion));
            CambiarColor(color);
        }

        public Punto Posicion { get; private set; }
        public string Color { get; private set; }

        public abstract string Tipo { get; }
        public abstract double Area();

        /// <summary>
        /// MemberwiseClone copia todos los campos (copia superficial); después se
        /// reemplazan los que son referencias mutables para que la copia sea profunda.
        /// Las subclases con campos referencia propios deben redefinir CopiarReferencias.
        /// </summary>
        public Figura Clonar()
        {
            var copia = (Figura)MemberwiseClone();
            copia.Posicion = Posicion.Copiar();
            CopiarReferencias(copia);
            return copia;
        }

        protected virtual void CopiarReferencias(Figura copia)
        {
        }

        public void MoverA(int x, int y)
        {
            Posicion.X = x;
            Posicion.Y = y;
        }

        public void Desplazar(int dx, int dy) => MoverA(Posicion.X + dx, Posicion.Y + dy);

        public void CambiarColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
                throw new ArgumentException("El color es obligatorio.", nameof(color));
            Color = color;
        }

        public abstract string Medidas();
    }
}
