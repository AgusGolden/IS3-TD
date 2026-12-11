using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Domain;


namespace Services.DAO
{
    public class SqlLogger : ILogger
    {
        private string _connStr;
        public SqlLogger(string connStr) => _connStr = connStr;

        public void Store(Log log)
        {
            try
            {
                if (log == null)
                    throw new ArgumentNullException(nameof(log));

                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO Logs (Date, Message, Severity) VALUES (@dat, @msg, @sev)", conn))
                    {
                        cmd.Parameters.AddWithValue("@dat", log.Date);
                        cmd.Parameters.AddWithValue("@msg", log.Message);
                        cmd.Parameters.AddWithValue("@sev", (int)log.Severity);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar log en base de datos", ex);
            }
        }


        public List<Log> GetAll()
        {
            List<Log> logs = new List<Log>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Message, Severity FROM Logs", conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                logs.Add(new Log
                                {
                                    Message = reader.GetString(0),
                                    Severity = (Severity)reader.GetInt32(1)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al leer logs desde base de datos", ex);
            }

            return logs;
        }
    }
}
