using Npgsql;
using projekakhir_pbo.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace projekakhir_pbo.Repositories
{
    public class PanenRepository
    {
        private readonly string _connString;

        public PanenRepository(string connString)
        {
            _connString = connString;
        }

        // --- CRUD ---
        public List<Panen> GetAll()
        {
            var list = new List<Panen>();

            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"
                    SELECT pa.id_panen, pa.id_petani, p.nama_petani,
                           pa.id_tanaman, t.nama_tanaman,
                           pa.tanggal_panen, pa.hasil_panen_kg, pa.kualitas
                    FROM panen pa
                    JOIN petani p ON pa.id_petani = p.id_petani
                    JOIN tanaman t ON pa.id_tanaman = t.id_tanaman
                    ORDER BY pa.tanggal_panen DESC;
                ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var panen = new Panen
                        {
                            IdPanen = reader.GetInt32(0),
                            IdPetani = reader.GetInt32(1),
                            NamaPetani = reader.GetString(2),
                            IdTanaman = reader.GetInt32(3),
                            NamaTanaman = reader.GetString(4),
                            TanggalPanen = reader.GetDateTime(5),
                            HasilPanenKg = reader.GetDecimal(6),
                            Kualitas = reader.GetString(7)
                        };
                        list.Add(panen);
                    }
                }
            }

            return list;
        }

        public void Add(Panen panen)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"INSERT INTO panen (id_petani, id_tanaman, tanggal_panen, hasil_panen_kg, kualitas)
                               VALUES (@id_petani, @id_tanaman, @tanggal_panen, @hasil_panen_kg, @kualitas)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id_petani", panen.IdPetani);
                    cmd.Parameters.AddWithValue("@id_tanaman", (object)panen.IdTanaman ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tanggal_panen", panen.TanggalPanen);
                    cmd.Parameters.AddWithValue("@hasil_panen_kg", panen.HasilPanenKg);
                    cmd.Parameters.AddWithValue("@kualitas", panen.Kualitas);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Panen panen)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"UPDATE panen 
                               SET id_petani=@id_petani, id_tanaman=@id_tanaman, tanggal_panen=@tanggal_panen, 
                                   hasil_panen_kg=@hasil_panen_kg, kualitas=@kualitas
                               WHERE id_panen=@id_panen";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id_panen", panen.IdPanen);
                    cmd.Parameters.AddWithValue("@id_petani", panen.IdPetani);
                    cmd.Parameters.AddWithValue("@id_tanaman", (object)panen.IdTanaman ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tanggal_panen", panen.TanggalPanen);
                    cmd.Parameters.AddWithValue("@hasil_panen_kg", panen.HasilPanenKg);
                    cmd.Parameters.AddWithValue("@kualitas", panen.Kualitas);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"DELETE FROM panen WHERE id_panen=@id_panen";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id_panen", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- Chart ---
        public List<(string NamaTanaman, decimal TotalPanen)> GetChartData()
        {
            var result = new List<(string, decimal)>();

            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"
                    SELECT t.nama_tanaman, COALESCE(SUM(p.hasil_panen_kg),0) AS total_panen
                    FROM tanaman t
                    LEFT JOIN panen p ON p.id_tanaman = t.id_tanaman
                    GROUP BY t.nama_tanaman
                    ORDER BY t.nama_tanaman;
                ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string nama = reader.GetString(0);
                        decimal total = reader.GetDecimal(1);
                        result.Add((nama, total));
                    }
                }
            }
            return result;
        }

        // --- VIEW ---
        public DataTable GetLaporanPanen()
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "SELECT * FROM v_laporan_panen";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
        }

        // --- FUNCTION ---
        public decimal GetTotalPanen(int idPetani)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "SELECT fn_total_panen(@id_petani)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id_petani", idPetani);
                    return (decimal)cmd.ExecuteScalar();
                }
            }
        }

        // --- PROCEDURE ---
        public void AddPanenProcedure(int idPetani, DateTime tanggal, decimal hasil, string kualitas)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "CALL sp_tambah_panen(@id_petani, @tanggal, @hasil, @kualitas)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id_petani", idPetani);
                    cmd.Parameters.AddWithValue("@tanggal", tanggal);
                    cmd.Parameters.AddWithValue("@hasil", hasil);
                    cmd.Parameters.AddWithValue("@kualitas", kualitas);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- TRANSACTION ---
        public void AddPanenTransaction(Panen panen)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sql = @"INSERT INTO panen(id_petani, id_tanaman, tanggal_panen, hasil_panen_kg, kualitas)
                                       VALUES(@id_petani, @id_tanaman, @tanggal, @hasil, @kualitas)";
                        using (var cmd = new NpgsqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id_petani", panen.IdPetani);
                            cmd.Parameters.AddWithValue("@id_tanaman", (object)panen.IdTanaman ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@tanggal", panen.TanggalPanen);
                            cmd.Parameters.AddWithValue("@hasil", panen.HasilPanenKg);
                            cmd.Parameters.AddWithValue("@kualitas", panen.Kualitas);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit(); // 
                    }
                    catch
                    {
                        tran.Rollback(); // 
                    }
                }
            }
        }


        public DataTable GetLogAktivitas()
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "SELECT * FROM log_aktivitas ORDER BY waktu DESC";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
        }

    }
}
