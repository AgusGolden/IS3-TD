using System;
using Domain;

namespace Services.Lectores
{
    /// <summary>Arma el registro leído: si el Domain rechaza los datos, el error queda asociado a la línea.</summary>
    internal static class Registros
    {
        public static RegistroLeido Crear(string banco, int linea, DateTime fecha, string descripcion, decimal importe, string referencia)
        {
            try
            {
                return RegistroLeido.Ok(linea, new Movimiento(banco, fecha, descripcion, importe, referencia));
            }
            catch (ArgumentException ex)
            {
                return RegistroLeido.ConError(linea, ex.Message);
            }
        }
    }
}
