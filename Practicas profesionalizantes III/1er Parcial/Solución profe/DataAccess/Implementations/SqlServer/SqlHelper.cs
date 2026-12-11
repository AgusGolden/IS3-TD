using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace DataAccess.Implementations.SqlServer
{
    internal static class SqlHelper
    {
        private static readonly string _connectionString;

        static SqlHelper()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["PrimerParcial_Campo"].ConnectionString;
        }

        internal static int ExecuteNonQuerySP(string commandText, CommandType commandType, params SqlParameter[] parameters)
        {
            _CheckNullables(parameters);

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand(commandText, connection) { CommandType = commandType })
                    {
                        command.Parameters.AddRange(parameters);
                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public static SqlDataReader ExecuteReader(String commandText, CommandType commandType, params SqlParameter[] parameters)
        {
            SqlConnection conn = new SqlConnection(_connectionString);

            using (SqlCommand cmd = new SqlCommand(commandText, conn) { CommandType = commandType }) 
            {
                cmd.Parameters.AddRange(parameters);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                return reader;
            }
        }

        private static void _CheckNullables(SqlParameter[] parameters)
        {
            foreach (SqlParameter item in parameters)
            {
                if (item.SqlValue == null)
                {
                    item.SqlValue = DBNull.Value;
                }
            }

        }
    }
}
