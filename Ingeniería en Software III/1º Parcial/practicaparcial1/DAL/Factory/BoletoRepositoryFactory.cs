using DAL.Repositories;
using DOMAIN.Repositories;
using System;
using System.Configuration;
using System.IO;

namespace DAL.Factory
{
    // Factory del patron Repository: decide que backend usar segun App.config,
    // sin que BLL ni UI conozcan las implementaciones concretas.
    public static class BoletoRepositoryFactory
    {
        private const string ClaveTipo = "TipoRepositorio";
        private const string ClaveRuta = "RutaArchivoBoletos";

        // La instancia se crea una sola vez y se reutiliza durante toda la ejecucion.
        private static IBoletoRepository repositorio;

        public static IBoletoRepository CrearRepositorio()
        {
            if (repositorio == null)
            {
                repositorio = Construir(LeerTipo());
            }

            return repositorio;
        }

        private static IBoletoRepository Construir(TipoRepositorio tipo)
        {
            switch (tipo)
            {
                case TipoRepositorio.Memoria:
                    return new BoletoRepositoryMemoria();

                case TipoRepositorio.Archivo:
                    string ruta = ConfigurationManager.AppSettings[ClaveRuta];

                    if (string.IsNullOrWhiteSpace(ruta))
                    {
                        ruta = "boletos.txt";
                    }

                    if (!Path.IsPathRooted(ruta))
                    {
                        ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ruta);
                    }

                    return new BoletoRepositoryArchivo(ruta);

                default:
                    throw new ConfigurationErrorsException("Tipo de repositorio no soportado: " + tipo);
            }
        }

        private static TipoRepositorio LeerTipo()
        {
            string valor = ConfigurationManager.AppSettings[ClaveTipo];
            TipoRepositorio tipo;

            if (string.IsNullOrWhiteSpace(valor))
            {
                return TipoRepositorio.Memoria;
            }

            if (!Enum.TryParse(valor, true, out tipo) || !Enum.IsDefined(typeof(TipoRepositorio), tipo))
            {
                throw new ConfigurationErrorsException(
                    "El valor '" + valor + "' de la clave '" + ClaveTipo + "' no es valido. Use Memoria o Archivo.");
            }

            return tipo;
        }
    }
}
