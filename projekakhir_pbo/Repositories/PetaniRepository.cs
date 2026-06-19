using Npgsql;
using projekakhir_pbo.Models;
using System.Collections.Generic;

namespace projekakhir_pbo.Repositories
{
    public class PetaniRepository
    {
        private readonly string _connString;

        public PetaniRepository(string connString)
        {
            _connString = connString;
        }

        public List<Petani> GetAll()
        {
            var list = new List<Petani>();
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"SELECT p.id_petani, p.nama_petani, p.no_hp, a.jalan, 
                                      kel.kelurahan, kec.kecamatan, p.id_alamat, kel.id_kelurahan, kec.id_kecamatan
                               FROM petani p
                               JOIN alamat a ON p.id_alamat = a.id_alamat
                               JOIN kelurahan kel ON a.id_kelurahan = kel.id_kelurahan
                               JOIN kecamatan kec ON kel.id_kecamatan = kec.id_kecamatan
                               ORDER BY p.id_petani ASC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Petani
                        {
                            IdPetani = reader.GetInt32(0),
                            NamaPetani = reader.GetString(1),
                            NoHp = reader.GetString(2),
                            Jalan = reader.GetString(3),
                            Kelurahan = reader.GetString(4),
                            Kecamatan = reader.GetString(5),
                            IdAlamat = reader.GetInt32(6),
                            IdKelurahan = reader.GetInt32(7),
                            IdKecamatan = reader.GetInt32(8)
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Petani petani)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sqlAlamat = @"INSERT INTO alamat (jalan, id_kelurahan) 
                                     VALUES (@jalan, @kel) RETURNING id_alamat";
                int idAlamat;
                using (var cmdAlamat = new NpgsqlCommand(sqlAlamat, conn))
                {
                    cmdAlamat.Parameters.AddWithValue("@jalan", petani.Jalan);
                    cmdAlamat.Parameters.AddWithValue("@kel", petani.IdKelurahan);
                    idAlamat = (int)cmdAlamat.ExecuteScalar();
                }

                string sqlPetani = @"INSERT INTO petani (nama_petani, no_hp, id_alamat) 
                                     VALUES (@nama, @hp, @alamat)";
                using (var cmdPetani = new NpgsqlCommand(sqlPetani, conn))
                {
                    cmdPetani.Parameters.AddWithValue("@nama", petani.NamaPetani);
                    cmdPetani.Parameters.AddWithValue("@hp", petani.NoHp);
                    cmdPetani.Parameters.AddWithValue("@alamat", idAlamat);
                    cmdPetani.ExecuteNonQuery();
                }
            }
        }

        public void Update(Petani petani)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sqlAlamat = @"UPDATE alamat 
                                     SET jalan=@jalan, id_kelurahan=@kel 
                                     WHERE id_alamat=@alamat";
                using (var cmdAlamat = new NpgsqlCommand(sqlAlamat, conn))
                {
                    cmdAlamat.Parameters.AddWithValue("@jalan", petani.Jalan);
                    cmdAlamat.Parameters.AddWithValue("@kel", petani.IdKelurahan);
                    cmdAlamat.Parameters.AddWithValue("@alamat", petani.IdAlamat);
                    cmdAlamat.ExecuteNonQuery();
                }

                string sqlPetani = @"UPDATE petani 
                                     SET nama_petani=@nama, no_hp=@hp 
                                     WHERE id_petani=@id";
                using (var cmdPetani = new NpgsqlCommand(sqlPetani, conn))
                {
                    cmdPetani.Parameters.AddWithValue("@nama", petani.NamaPetani);
                    cmdPetani.Parameters.AddWithValue("@hp", petani.NoHp);
                    cmdPetani.Parameters.AddWithValue("@id", petani.IdPetani);
                    cmdPetani.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "DELETE FROM petani WHERE id_petani=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
