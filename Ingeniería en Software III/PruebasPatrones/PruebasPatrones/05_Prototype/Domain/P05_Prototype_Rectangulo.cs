namespace PruebasPatrones.P05_Prototype.Domain
{
    // ConcretePrototype
    public class P05_Prototype_Rectangulo : P05_Prototype_Figura
    {
        public int Ancho { get; set; }
        public int Alto { get; set; }

        public override P05_Prototype_Figura Clonar()
        {
            // Si esta clase tuviera referencias propias (listas, otros objetos), se duplicarían acá también
            return ClonarProfundo();
        }

        public override string ToString()
        {
            return $"Rectángulo [Color={Color}, Pos=({PosX},{PosY}), {Ancho}x{Alto}, {Estilo}]";
        }
    }
}
