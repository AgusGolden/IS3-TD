using System.Collections.Generic;
using Domain;

namespace Services.Lectores
{
    /// <summary>
    /// PRODUCTO del Factory Method. Sabe interpretar UN formato de archivo.
    /// No valida reglas de negocio (fechas futuras, duplicados): eso es de la BLL.
    /// </summary>
    public interface ILectorExtracto
    {
        string Formato { get; }
        IEnumerable<RegistroLeido> Leer(string banco, string contenido);
    }
}
