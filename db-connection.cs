using System;
using System.Data;
using Npgsql;

class Db
{
    private readonly string _cs =
        "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=responsi-dien";

    public DataTable Tabel(string sql)
    {
        using (var conn = new NpgsqlConnection(_cs))
        using (var cmd = new NpgsqlCommand(sql, conn))
        {
            conn.Open();
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }
    }


    public int Jalankan(string sql, params object[] nilai)
    {
        using (var conn = new NpgsqlConnection(_cs))
        using (var cmd = new NpgsqlCommand(sql, conn))
        {
            foreach (var n in nilai)
                cmd.Parameters.Add(new NpgsqlParameter { Value = n });  
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
