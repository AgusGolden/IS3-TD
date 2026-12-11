using System;
using DAL;
using Domain;
using Services;

namespace BLL.Subsistemas
{
    /// <summary>Subsistema: alta y baja de inscripciones con su comprobante.</summary>
    public class RegistroInscripcionBLL
    {
        private readonly InscripcionDAL _dal = new InscripcionDAL();
        private readonly GeneradorComprobantes _comprobantes;

        public RegistroInscripcionBLL(GeneradorComprobantes comprobantes)
        {
            _comprobantes = comprobantes ?? throw new ArgumentNullException(nameof(comprobantes));
        }

        public Inscripcion Registrar(int legajo, Comision comision)
        {
            var inscripcion = new Inscripcion(legajo, comision, DateTime.Now, _comprobantes.Siguiente());
            _dal.Insertar(inscripcion);
            return inscripcion;
        }

        public bool Eliminar(int legajo, string codigoComision) => _dal.Eliminar(legajo, codigoComision);
    }
}
