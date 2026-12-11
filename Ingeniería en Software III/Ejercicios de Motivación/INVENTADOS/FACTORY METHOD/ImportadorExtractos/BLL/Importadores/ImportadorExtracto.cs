using System;
using Domain;
using DAL;
using Services.Lectores;

namespace BLL.Importadores
{
    /// <summary>
    /// CREATOR del Factory Method. Tiene TODA la lógica de importación (validar, descartar
    /// duplicados, guardar, resumir) y la escribe contra ILectorExtracto.
    /// Qué lector concreto usar lo deciden las subclases en CrearLector().
    /// </summary>
    public abstract class ImportadorExtracto
    {
        private readonly MovimientoDAL _dal = new MovimientoDAL();

        public abstract string Banco { get; }

        /// <summary>FACTORY METHOD: cada banco crea (y configura) el lector de su formato.</summary>
        protected abstract ILectorExtracto CrearLector();

        public ResultadoImportacion Importar(string contenido, DateTime hoy)
        {
            ILectorExtracto lector = CrearLector();
            var resultado = new ResultadoImportacion(Banco, lector.Formato);

            foreach (RegistroLeido registro in lector.Leer(Banco, contenido))
            {
                if (!registro.EsValido)
                {
                    resultado.AgregarError(registro.Linea, registro.Error);
                    continue;
                }

                Movimiento m = registro.Movimiento;
                if (m.Fecha > hoy.Date)
                {
                    resultado.AgregarError(registro.Linea, $"fecha futura ({m.Fecha:dd/MM/yyyy})");
                    continue;
                }
                if (_dal.Existe(m.Banco, m.Referencia))
                {
                    resultado.SumarDuplicado();
                    continue;
                }

                _dal.Insertar(m);
                resultado.SumarImportado(m);
            }
            return resultado;
        }
    }
}
