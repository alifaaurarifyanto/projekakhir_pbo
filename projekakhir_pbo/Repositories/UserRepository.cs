using Npgsql;
using projekakhir_pbo.Models;
using System.Collections.Generic;

namespace projekakhir_pbo.Repositories
{
    public class UserRepository
    {
        private readonly string _connString;

        public UserRepository(string connString)
        {
            _connString = connString;
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"SELECT u.id_user, u.username, u.password, u.id_role, r.nama_role, u.nama_lengkap
                               FROM users u
                               JOIN role r ON u.id_role = r.id_role";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new User
                        {
                            IdUser = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Password = reader.GetString(2),
                            IdRole = reader.GetInt32(3),
                            NamaRole = reader.GetString(4),
                            NamaLengkap = reader.GetString(5)
                        });
                    }
                }
            }
            return list;
        }

        public void Add(User user)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"INSERT INTO users (username, password, id_role, nama_lengkap)
                               VALUES (@username, @password, @role, @nama)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                    cmd.Parameters.AddWithValue("@role", user.IdRole);
                    cmd.Parameters.AddWithValue("@nama", user.NamaLengkap);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(User user)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = @"UPDATE users 
                               SET username=@username, password=@password, id_role=@role, nama_lengkap=@nama 
                               WHERE id_user=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@password", user.Password);
                    cmd.Parameters.AddWithValue("@role", user.IdRole);
                    cmd.Parameters.AddWithValue("@nama", user.NamaLengkap);
                    cmd.Parameters.AddWithValue("@id", user.IdUser);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                string sql = "DELETE FROM users WHERE id_user=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
