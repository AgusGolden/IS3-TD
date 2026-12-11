using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Services.Domain;

namespace DAO
{
    public class SqlLogger : ILogger
    {
        /*
        private readonly string _connectionString;
        public SqlLogger(string connectionString)
        {
            _connectionString = ApplicationSettings.SqlConnectionString;
        }
        */

        public void Store(Log log)
        {
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@Message", log.Message),
                new SqlParameter("@Severity", (int)log.Severity),
                new SqlParameter("@DateCreated", DateTime.Now),
            };
            SqlHelper.ExecuteNonQuerySP("InsertLog", CommandType.StoredProcedure, param);
        }

        public List<Log> GetAll()
        {
            List<Log> logs = new List<Log>();

            using (var reader = SqlHelper.ExecuteReader("GetAllLogs", CommandType.StoredProcedure))
            {
                while (reader.Read())
                {
                    logs.Add(new Log(
                        reader["Message"].ToString(),
                        (Severity)reader["Severity"],
                        (DateTime)reader["DateCreated"]
                    ));
                }
            }

            return logs;
        }
    }
}