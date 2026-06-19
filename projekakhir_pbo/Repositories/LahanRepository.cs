using Npgsql;
using projekakhir_pbo.Models;
using System.Collections.Generic;

namespace projekakhir_pbo.Repositories
{
    public class LahanRepository
    {
        private readonly string _connString;

        public LahanRepository(string connString)
        {
            _connString = connString;
        }

        public List<Lahan> GetAll()
        {
            var list = new List<Lahan>();
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"SELECT l.id_lahan, p.nama_petani, kel.kelurahan, l.nama_lahan, l.luas_lahan, a.jalan, l.id_petani, l.id_alamat
               FROM lahan l
               JOIN petani p ON l.id_petani = p.id_petani
               JOIN alamat a ON l.id_alamat = a.id_alamat
               JOIN kelurahan kel ON a.id_kelurahan = kel.id_kelurahan
               ORDER BY l.id_lahan ASC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Lahan
                        {
                            IdLahan = reader.GetInt32(0),
                            NamaPetani = reader.GetString(1),
                            Kelurahan = reader.GetString(2),
                            NamaLahan = reader.GetString(3),
                            LuasLahan = reader.GetDecimal(4),
                            Jalan = reader.GetString(5),
                            IdPetani = reader.GetInt32(6),
                            IdAlamat = reader.GetInt32(7)
                        });

                    }
                }
            }
            return list;
        }

        public void Add(Lahan lahan)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sqlAlamat = @"INSERT INTO alamat (jalan, id_kelurahan)
                                     VALUES (@jalan, @id_kelurahan)
                                     RETURNING id_alamat";
                int idAlamat;
                using (var cmdAlamat = new NpgsqlCommand(sqlAlamat, conn))
                {
                    cmdAlamat.Parameters.AddWithValue("@jalan", lahan.Jalan);
                    cmdAlamat.Parameters.AddWithValue("@id_kelurahan", lahan.IdAlamat);
                    idAlamat = (int)cmdAlamat.ExecuteScalar();
                }

                string sqlLahan = @"INSERT INTO lahan (id_petani, id_alamat, nama_lahan, luas_lahan)
                                    VALUES (@petani, @alamat, @nama, @luas)";
                using (var cmdLahan = new NpgsqlCommand(sqlLahan, conn))
                {
                    cmdLahan.Parameters.AddWithValue("@petani", lahan.IdPetani);
                    cmdLahan.Parameters.AddWithValue("@alamat", idAlamat);
                    cmdLahan.Parameters.AddWithValue("@nama", lahan.NamaLahan);
                    cmdLahan.Parameters.AddWithValue("@luas", lahan.LuasLahan);
                    cmdLahan.ExecuteNonQuery();
                }
            }
        }

        public void Update(Lahan lahan)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"UPDATE lahan 
                               SET id_petani=@petani, nama_lahan=@nama, luas_lahan=@luas
                               WHERE id_lahan=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@petani", lahan.IdPetani);
                    cmd.Parameters.AddWithValue("@nama", lahan.NamaLahan);
                    cmd.Parameters.AddWithValue("@luas", lahan.LuasLahan);
                    cmd.Parameters.AddWithValue("@id", lahan.IdLahan);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "DELETE FROM lahan WHERE id_lahan=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
