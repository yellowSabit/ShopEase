using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ShopEase.Data
{
    /// <summary>
    /// The ONLY class that knows how to talk to SQL Server.
    /// Forms never create SqlConnection objects themselves - they call these methods.
    /// </summary>
    public static class DbHelper
    {
        // Read the connection string once from App.config (<connectionStrings> section).
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ShopEaseDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // SELECT that returns many rows -> DataTable (perfect for a DataGridView)
        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table); // Fill opens and closes the connection for us
                }
                return table;
            }
        }

        // INSERT / UPDATE / DELETE -> number of rows affected
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // SELECT that returns ONE value (COUNT(*), SUM(...), SCOPE_IDENTITY() ...)
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        // Used by the "Test Connection" screen
        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();
                    message = "Connected to database '" + con.Database + "' on server '" +
                              con.DataSource + "'.";
                    return true;
                }
            }
            catch (SqlException ex)
            {
                message = "Connection failed: " + ex.Message;
                return false;
            }
        }
    }
}
