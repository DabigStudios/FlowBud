using System.Data;
using Microsoft.Data.SqlClient;

namespace FlowBud.Helpers;

public static class Db
{
    public static string ConnString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_flowbud;Integrated Security=True;
Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

    //Mengambil Data Tabel SELECT untuk DGV atau ComboBox

    public static DataTable GetTable(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if(parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }

        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    // Menjalankan perintah INSERT, UPDATE, atau DELETE sederhana
    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    //Mengambil 1 nilai tunggal seperti hasil COUNT atau SUM
    public static object? GetScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnString);
        using var cmd = new SqlCommand(sql, conn);
        if(parameters != null)
        {
            cmd.Parameters.AddRange(parameters);
        }
        conn.Open();
        return cmd.ExecuteScalar();
    }
}