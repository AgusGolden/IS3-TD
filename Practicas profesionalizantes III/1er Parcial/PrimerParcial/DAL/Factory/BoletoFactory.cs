using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using System.Configuration;
using DAL.Implementation.SQL_Server;

namespace DAL.Factory
{
    // Es responsable de la creación de nuevas instancias de Boleto
    public class Factory
    {
        private static int backendType;
        static Factory()
        {
            backendType = int.Parse(ConfigurationManager.AppSettings["BackendType"]);
        }

        // Memoria desactivada, solo SQL (=2)
        public static IBoletoRepository<Boleto> BoletoDao
        {
            get
            {
                
                if (backendType == (int)BackendType.SqlServer)
                {
                    return new BoletoRepository();
                }
                /*else if (backendType == (int)BackendType.Memory)
                {
                    return BoletoRepositoryMemory.Instance;
                }*/
                else
                {
                    throw new ArgumentException("BackendType no válido");
                }
            }
        }
    }

    internal enum BackendType
    {
        Memory = 1,
        SqlServer = 2
    }
}

