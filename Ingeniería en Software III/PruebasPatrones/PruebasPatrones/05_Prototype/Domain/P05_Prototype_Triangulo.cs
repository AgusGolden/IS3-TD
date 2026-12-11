namespace PruebasPatrones.P05_Prototype.Domain
{
    // ConcretePrototype
    public class P05_Prototype_Triangulo : P05_Prototype_Figura
    {
        public int Base { get; set; }
        public int Altura { get; set; }

        public override P05_Prototype_Figura Clonar()
        {
            // Si esta clase tuviera referencias propias (listas, otros objetos), se duplicarían acá también
            return ClonarProfundo();
        }

        public override string ToString()
        {
            return $"Triángulo [Color={Color}, Pos=({PosX},{PosY}), Base={Base}, Altura={Altura}, {Estilo}]";
        }
    }
}
