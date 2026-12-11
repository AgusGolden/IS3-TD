using System;
using DAL.Memoria;
using Domain.Dao;

namespace DAL
{
    /// <summary>
    /// Punto único donde se decide qué familia de DAOs usar. Las implementaciones
    /// concretas de los DAOs son internas a la DAL: afuera solo se ve IDaoFactory.
    /// </summary>
    public static class DaoFactoryProvider
    {
        public static IDaoFactory Crear(TipoPersistencia tipo)
        {
            switch (tipo)
            {
                case TipoPersistencia.Memoria: return new MemoriaDaoFactory();
                default: throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de persistencia no soportado.");
            }
        }

        /// <summary>Versión que recibe el valor como texto (por ejemplo, leído de App.config).</summary>
        public static IDaoFactory Crear(string tipo)
        {
            if (!Enum.TryParse(tipo, ignoreCase: true, result: out TipoPersistencia parseado)
                || !Enum.IsDefined(typeof(TipoPersistencia), parseado))
                throw new ArgumentException($"Tipo de persistencia desconocido: \"{tipo}\".", nameof(tipo));

            return Crear(parseado);
        }
    }
}
