using System.Collections.Generic;
using DAL;
using Domain;

namespace BLL.Subsistemas
{
    /// <summary>Subsistema: comisiones y cupos.</summary>
    public class CupoBLL
    {
        private readonly ComisionDAL _dal = new ComisionDAL();

        public Comision Obtener(string codigo) => _dal.Obtener(codigo);

        public IReadOnlyList<Comision> Listar() => _dal.ObtenerTodas();

        public string ValidarCupo(Comision comision)
            => comision.Libres > 0 ? null : $"la comisión {comision.Codigo} no tiene cupo ({comision.Cupo}/{comision.Cupo})";

        public void Reservar(Comision comision) => comision.Reservar();

        public void Liberar(Comision comision) => comision.Liberar();
    }
}
