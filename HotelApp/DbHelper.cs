using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace HotelApp
{
    public static class DbHelper
    {
        private static readonly string _conn = ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString;

        public static DataTable ExecuteDataTable(string commandText, CommandType commandType = CommandType.StoredProcedure, Dictionary<string, object> parameters = null)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = commandType;
                if (parameters != null)
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);

                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string commandText, Dictionary<string, object> parameters = null)
        {
            using (var conn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string commandText, Dictionary<string, object> parameters = null)
        {
            using (var conn = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
