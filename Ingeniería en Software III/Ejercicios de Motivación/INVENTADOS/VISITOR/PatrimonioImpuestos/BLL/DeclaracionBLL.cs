using System;
using System.Collections.Generic;
using BLL.Visitantes;
using DAL;
using Domain;
using Services;

namespace BLL
{
    /// <summary>Recorre el patrimonio de cada contribuyente con los distintos visitantes.</summary>
    public class DeclaracionBLL
    {
        private readonly ContribuyenteDAL _dal = new ContribuyenteDAL();
        private readonly ReglasValuacion _reglas;

        public DeclaracionBLL(ICotizacionService cotizacion, int periodoFiscal)
        {
            _reglas = new ReglasValuacion(cotizacion, new DateTime(periodoFiscal, 12, 31));
        }

        public DateTime FechaCierre => _reglas.FechaCierre;

        public IReadOnlyList<Contribuyente> Contribuyentes() => _dal.ObtenerTodos();

        public ValuacionVisitante Valuar(Contribuyente c) => Aplicar(c, new ValuacionVisitante(_reglas));

        public ImpuestoPatrimonioVisitante LiquidarImpuesto(Contribuyente c) => Aplicar(c, new ImpuestoPatrimonioVisitante(_reglas));

        public ValidadorVisitante Validar(Contribuyente c) => Aplicar(c, new ValidadorVisitante(_reglas.FechaCierre));

        public string GenerarDeclaracion(Contribuyente c) => Aplicar(c, new DeclaracionJuradaVisitante(_reglas)).Texto;

        private static T Aplicar<T>(Contribuyente c, T visitante) where T : Domain.Bienes.IVisitanteBien
        {
            c.Aceptar(visitante);
            return visitante;
        }
    }
}
