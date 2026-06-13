using Npgsql;
using projekakhir_pbo.Models;
using System;
using System.Data;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcUsers : UserControl
    {
        public UcUsers()
        {
            InitializeComponent();
            LoadData();
            LoadRoles();
        }

        private void LoadData()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = @"SELECT u.id_user, u.username, r.nama_role 
                               FROM users u
                               JOIN role r ON u.id_role = r.id_role";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void LoadRoles()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT id_role, nama_role FROM role";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    cbRole.DataSource = dt;
                    cbRole.DisplayMember = "nama_role";
                    cbRole.ValueMember = "id_role";
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "INSERT INTO users (username, password, id_role) VALUES (@username, @password, @role)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@role", cbRole.SelectedValue);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_user"].Value);
                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = "UPDATE users SET username=@username, password=@password, id_role=@role WHERE id_user=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@role", cbRole.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_user"].Value);
                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = "DELETE FROM users WHERE id_user=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
        }
    }
}
