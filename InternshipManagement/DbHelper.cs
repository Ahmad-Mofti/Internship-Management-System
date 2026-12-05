using System;
using System.Data;
using System.Data.SqlClient;

public static class DbHelper
{
    private static string connString = "Data Source = . ; Initial Catalog = internshipDB ; Integrated Security = true";

    public static SqlConnection GetConnection() => new SqlConnection(connString);

    public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
    {
        using (var conn = GetConnection())
        using (var cmd = new SqlCommand(query, conn))
        {
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt); 
            }
            return dt;
        }
    }

    public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
    {
        using (var conn = GetConnection())
        using (var cmd = new SqlCommand(query, conn))
        {
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}