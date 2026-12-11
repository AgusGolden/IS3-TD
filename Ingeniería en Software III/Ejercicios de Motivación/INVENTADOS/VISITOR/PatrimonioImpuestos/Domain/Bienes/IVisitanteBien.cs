namespace Domain.Bienes
{
    /// <summary>
    /// VISITOR: una operación sobre el patrimonio, con un método por CADA tipo de bien.
    /// Agregar una operación = una clase nueva que implemente esto; los bienes no se tocan.
    /// </summary>
    public interface IVisitanteBien
    {
        void Visitar(Inmueble inmueble);
        void Visitar(Automotor automotor);
        void Visitar(CuentaBancaria cuenta);
        void Visitar(PlazoFijo plazoFijo);
        void Visitar(TenenciaAcciones acciones);
    }
}
