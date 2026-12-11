using System;

namespace Domain
{
    public class Rectangulo : Figura
    {
        public Rectangulo(Punto posicion, string color, double ancho, double alto) : base(posicion, color)
        {
            if (ancho <= 0 || alto <= 0)
                throw new ArgumentOutOfRangeException(nameof(ancho), "Ancho y alto deben ser mayores a 0.");
            Ancho = ancho;
            Alto = alto;
        }

        public double Ancho { get; }
        public double Alto { get; }

        public override string Tipo => "Rectángulo";
        public override double Area() => Ancho * Alto;
        public override string Medidas() => $"{Ancho} x {Alto}";
    }
}
