using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace projekakhir_pbo.UserControls
{
    public partial class UcLahan : UserControl
    {
        public UcLahan()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT * FROM lahan";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "INSERT INTO lahan (nama_lahan, lokasi) VALUES (@nama, @lokasi)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                    cmd.Parameters.AddWithValue("@lokasi", txtLokasi.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_lahan"].Value);
                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = "UPDATE lahan SET nama_lahan=@nama, lokasi=@lokasi WHERE id_lahan=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@lokasi", txtLokasi.Text);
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
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_lahan"].Value);
                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = "DELETE FROM lahan WHERE id_lahan=@id";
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
