using System;

namespace Domain
{
    public class Circulo : Figura
    {
        public Circulo(Punto posicion, string color, double radio) : base(posicion, color)
        {
            if (radio <= 0)
                throw new ArgumentOutOfRangeException(nameof(radio), "El radio debe ser mayor a 0.");
            Radio = radio;
        }

        public double Radio { get; }

        public override string Tipo => "Círculo";
        public override double Area() => Math.PI * Radio * Radio;
        public override string Medidas() => $"radio {Radio}";
    }
}
