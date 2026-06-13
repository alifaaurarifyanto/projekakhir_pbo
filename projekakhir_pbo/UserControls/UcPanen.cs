using Npgsql;
using projekakhir_pbo.Models;
using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace projekakhir_pbo.UserControls
{
    public partial class UcPanen : UserControl
    {
        public UcPanen()
        {
            InitializeComponent();
            LoadComboBox();
            LoadData();
            LoadChart();
        }

        private void LoadComboBox()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();

                // Lahan
                string sqlLahan = "SELECT id_lahan, nama_lahan FROM lahan";
                using (var cmd = new NpgsqlCommand(sqlLahan, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    cbLahan.DataSource = dt;
                    cbLahan.DisplayMember = "nama_lahan";
                    cbLahan.ValueMember = "id_lahan";
                }

                // Tanaman
                string sqlTanaman = "SELECT id_tanaman, nama_tanaman FROM tanaman";
                using (var cmd = new NpgsqlCommand(sqlTanaman, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    cbTanaman.DataSource = dt;
                    cbTanaman.DisplayMember = "nama_tanaman";
                    cbTanaman.ValueMember = "id_tanaman";
                }
            }
        }

        private void LoadData()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = @"SELECT p.id_panen, l.nama_lahan, t.nama_tanaman, 
                                      p.tanggal_panen, p.hasil_panen_kg, p.kualitas
                               FROM panen p
                               JOIN lahan l ON p.id_lahan = l.id_lahan
                               JOIN tanaman t ON p.id_tanaman = t.id_tanaman";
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
                string sql = @"INSERT INTO panen (id_lahan, id_tanaman, tanggal_panen, hasil_panen_kg, kualitas) 
                               VALUES (@lahan, @tanaman, @tanggal, @hasil, @kualitas)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@lahan", cbLahan.SelectedValue);
                    cmd.Parameters.AddWithValue("@tanaman", cbTanaman.SelectedValue);
                    cmd.Parameters.AddWithValue("@tanggal", dtTanggal.Value);
                    cmd.Parameters.AddWithValue("@hasil", Convert.ToInt32(txtHasil.Text));
                    cmd.Parameters.AddWithValue("@kualitas", txtKualitas.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
            LoadChart();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_panen"].Value);
                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = @"UPDATE panen 
                                   SET id_lahan=@lahan, id_tanaman=@tanaman, tanggal_panen=@tanggal, 
                                       hasil_panen_kg=@hasil, kualitas=@kualitas
                                   WHERE id_panen=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@lahan", cbLahan.SelectedValue);
                        cmd.Parameters.AddWithValue("@tanaman", cbTanaman.SelectedValue);
                        cmd.Parameters.AddWithValue("@tanggal", dtTanggal.Value);
                        cmd.Parameters.AddWithValue("@hasil", Convert.ToInt32(txtHasil.Text));
                        cmd.Parameters.AddWithValue("@kualitas", txtKualitas.Text);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                LoadChart();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_panen"].Value);
                using (var conn = new NpgsqlConnection(Database.ConnString))
                {
                    conn.Open();
                    string sql = "DELETE FROM panen WHERE id_panen=@id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                LoadChart();
            }
        }

        private void LoadChart()
        {
            chartPanen.Series.Clear();
            chartPanen.ChartAreas.Clear();
            chartPanen.ChartAreas.Add(new ChartArea("MainArea"));

            Series series = new Series("PanenSeries");
            series.ChartType = SeriesChartType.Column;

            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = @"SELECT t.nama_tanaman, SUM(p.hasil_panen_kg) AS total_hasil
                               FROM panen p
                               JOIN tanaman t ON p.id_tanaman = t.id_tanaman
                               GROUP BY t.nama_tanaman";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        series.Points.AddXY(reader["nama_tanaman"].ToString(),
                                            Convert.ToInt32(reader["total_hasil"]));
                    }
                }
            }

            chartPanen.Series.Add(series);
        }
    }
}
