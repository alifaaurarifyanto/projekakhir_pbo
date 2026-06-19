using Npgsql;
using projekakhir_pbo.Models;
using System.Collections.Generic;

namespace projekakhir_pbo.Repositories
{
    public class TanamanRepository
    {
        private readonly string _connString;

        public TanamanRepository(string connString)
        {
            _connString = connString;
        }

        public List<Tanaman> GetAll()
        {
            var list = new List<Tanaman>();
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "SELECT id_tanaman, nama_tanaman, jenis_tanaman, umur_panen_hari FROM tanaman ORDER BY id_tanaman ASC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Tanaman
                        {
                            IdTanaman = reader.GetInt32(0),
                            NamaTanaman = reader.GetString(1),
                            JenisTanaman = reader.GetString(2),
                            UmurPanenHari = reader.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Tanaman tanaman)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"INSERT INTO tanaman (nama_tanaman, jenis_tanaman, umur_panen_hari) 
                               VALUES (@nama, @jenis, @umur)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", tanaman.NamaTanaman);
                    cmd.Parameters.AddWithValue("@jenis", tanaman.JenisTanaman);
                    cmd.Parameters.AddWithValue("@umur", tanaman.UmurPanenHari);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Tanaman tanaman)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"UPDATE tanaman 
                               SET nama_tanaman=@nama, jenis_tanaman=@jenis, umur_panen_hari=@umur 
                               WHERE id_tanaman=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", tanaman.NamaTanaman);
                    cmd.Parameters.AddWithValue("@jenis", tanaman.JenisTanaman);
                    cmd.Parameters.AddWithValue("@umur", tanaman.UmurPanenHari);
                    cmd.Parameters.AddWithValue("@id", tanaman.IdTanaman);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "DELETE FROM tanaman WHERE id_tanaman=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
