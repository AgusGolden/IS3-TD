using System;
using System.Configuration;
using System.IO;
using PruebasPatrones.P24_Repository.Domain;

namespace PruebasPatrones.P24_Repository.DAL
{
    // Factory: el ÚNICO lugar que conoce las clases concretas de repositorio.
    // Para sumar SQL Server se agrega un valor al enum y un case acá; la BLL no se toca.
    public static class P24_Repository_RepositoryFactory
    {
        public static P24_Repository_IProductoRepository Crear(P24_Repository_TipoPersistencia tipo, string rutaArchivo = "productos.txt")
        {
            switch (tipo)
            {
                case P24_Repository_TipoPersistencia.Memoria:
                    return new P24_Repository_ProductoRepositoryMemoria();
                case P24_Repository_TipoPersistencia.Archivo:
                    string ruta = Path.IsPathRooted(rutaArchivo)
                        ? rutaArchivo
                        : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaArchivo);
                    return new P24_Repository_ProductoRepositoryArchivo(ruta);
                default:
                    throw new ArgumentOutOfRangeException(nameof(tipo), "Tipo de persistencia no soportado: " + tipo);
            }
        }

        // Lee <add key="P24_TipoRepositorio" value="Memoria|Archivo" /> del App.config
        public static P24_Repository_IProductoRepository CrearDesdeConfiguracion()
        {
            string valor = ConfigurationManager.AppSettings["P24_TipoRepositorio"];
            if (string.IsNullOrWhiteSpace(valor))
                valor = P24_Repository_TipoPersistencia.Memoria.ToString();

            P24_Repository_TipoPersistencia tipo;
            if (!Enum.TryParse(valor, true, out tipo) || !Enum.IsDefined(typeof(P24_Repository_TipoPersistencia), tipo))
                throw new ConfigurationErrorsException($"P24_TipoRepositorio='{valor}' no es válido. Use Memoria o Archivo.");

            string ruta = ConfigurationManager.AppSettings["P24_RutaArchivo"];
            return Crear(tipo, string.IsNullOrWhiteSpace(ruta) ? "productos.txt" : ruta);
        }
    }
}
