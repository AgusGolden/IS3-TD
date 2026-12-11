namespace PruebasPatrones.P05_Prototype.Domain
{
    // ConcretePrototype
    public class P05_Prototype_Circulo : P05_Prototype_Figura
    {
        public int Radio { get; set; }

        public override P05_Prototype_Figura Clonar()
        {
            // Si esta clase tuviera referencias propias (listas, otros objetos), se duplicarían acá también
            return ClonarProfundo();
        }

        public override string ToString()
        {
            return $"Círculo [Color={Color}, Pos=({PosX},{PosY}), Radio={Radio}, {Estilo}]";
        }
    }
}
