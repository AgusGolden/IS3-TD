using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Configuration;

namespace DAL.Database
{
    /// <summary>
    /// Singleton para obtener la cadena de conexión desde App.config.
    /// No ejecuta consultas, solo mantiene la conexión compartida.
    /// </summary>
    public sealed class DatabaseConnection
    {
        private static DatabaseConnection _instance;
        private static readonly object _lock = new object();

        public string ConnectionString { get; }

        // Constructor privado → previene instanciación directa
        private DatabaseConnection()
        {
            // Lee la cadena de conexión desde App.config
            ConnectionString = ConfigurationManager
                                .ConnectionStrings["SGF_DB"]
                                .ConnectionString;
        }

        // Propiedad para obtener la instancia única
        public static DatabaseConnection Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new DatabaseConnection();
                    }
                }
                return _instance;
            }
        }
    }
}
