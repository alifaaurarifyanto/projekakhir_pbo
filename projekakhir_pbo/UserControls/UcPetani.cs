using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcPetani : UserControl
    {
        public UcPetani()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT * FROM petani";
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
                string sql = "INSERT INTO petani (nama, alamat) VALUES (@nama, @alamat)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_petani"].Value);
                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = "DELETE FROM petani WHERE id_petani=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_petani"].Value);

                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = "UPDATE petani SET nama=@nama, alamat=@alamat WHERE id_petani=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            else
            {
                MessageBox.Show("Pilih baris yang mau diupdate dulu!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



    }
}
