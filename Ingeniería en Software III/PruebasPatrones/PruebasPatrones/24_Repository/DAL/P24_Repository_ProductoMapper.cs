using System;
using System.Globalization;
using PruebasPatrones.P24_Repository.Domain;

namespace PruebasPatrones.P24_Repository.DAL
{
    // Mapper: traduce entre el objeto de dominio y su formato de almacenamiento (una línea de texto).
    // En una base de datos, este sería el lugar donde se lee un DataReader y se arma el objeto.
    internal static class P24_Repository_ProductoMapper
    {
        private const char Separador = ';';

        public static string ALinea(P24_Repository_Producto p)
        {
            return string.Join(Separador.ToString(), p.Id, p.Nombre, p.Precio.ToString(CultureInfo.InvariantCulture));
        }

        public static P24_Repository_Producto DesdeLinea(string linea)
        {
            string[] partes = linea.Split(Separador);
            if (partes.Length != 3) throw new FormatException("Línea de producto inválida: " + linea);
            return new P24_Repository_Producto(
                int.Parse(partes[0], CultureInfo.InvariantCulture),
                partes[1],
                decimal.Parse(partes[2], CultureInfo.InvariantCulture));
        }
    }
}
