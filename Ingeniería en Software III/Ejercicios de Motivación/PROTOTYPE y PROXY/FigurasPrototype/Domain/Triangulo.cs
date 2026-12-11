using System;

namespace Domain
{
    public class Triangulo : Figura
    {
        public Triangulo(Punto posicion, string color, double baseTriangulo, double altura) : base(posicion, color)
        {
            if (baseTriangulo <= 0 || altura <= 0)
                throw new ArgumentOutOfRangeException(nameof(baseTriangulo), "Base y altura deben ser mayores a 0.");
            Base = baseTriangulo;
            Altura = altura;
        }

        public double Base { get; }
        public double Altura { get; }

        public override string Tipo => "Triángulo";
        public override double Area() => Base * Altura / 2;
        public override string Medidas() => $"base {Base}, altura {Altura}";
    }
}
