using Npgsql;
using projekakhir_pbo;
using projekakhir_pbo.Models;
using System.Collections.Generic;

public class PetaniRepository
{
    public List<Petani> GetAll()
    {
        var list = new List<Petani>();
        using (var conn = new NpgsqlConnection(Database.ConnString))
        {
            conn.Open();
            string sql = "SELECT id_petani, nama, alamat, no_hp FROM petani";
            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Petani
                    {
                        IdPetani = reader.GetInt32(0),
                        Nama = reader.GetString(1),
                        Alamat = reader.GetString(2),
                        NoHp = reader.GetString(3)
                    });
                }
            }
        }
        return list;
    }

    public void Insert(Petani petani)
    {
        using (var conn = new NpgsqlConnection(Database.ConnString))
        {
            conn.Open();
            string sql = "INSERT INTO petani (nama, alamat, no_hp) VALUES (@nama, @alamat, @nohp)";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nama", petani.Nama);
                cmd.Parameters.AddWithValue("@alamat", petani.Alamat);
                cmd.Parameters.AddWithValue("@nohp", petani.NoHp);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
