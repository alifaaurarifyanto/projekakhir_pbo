using Npgsql;
using projekakhir_pbo.Models;
using projekakhir_pbo.Repositories;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcPanen : UserControl
    {
        private readonly PanenRepository _repo;

        public UcPanen()
        {
            InitializeComponent();
            _repo = new PanenRepository(Database.ConnString);
            LoadComboBox();
            LoadData();
            this.BackColor = Color.ForestGreen;
        }
        
        public UcPanen(int roleId) : this()
        {
            if (roleId == 2) // Manager → hanya view
            {
                btnTambah.Visible = false;
                btnUpdate.Visible = false;
                btnHapus.Visible = false;
                btnLog.Visible = false;
                dtTanggal.Visible = false;
                txtKualitas.Visible = false;
                txtHasil.Visible = false;
                cbPetani.Visible = false;
                cbTanaman.Visible = false;
            }
            else if (roleId == 3) // Staff
            {
                btnHapus.Visible = false;
            }
        }

        private void LoadComboBox()
        {
            // Petani
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sqlPetani = "SELECT id_petani, nama_petani FROM petani";
                using (var da = new NpgsqlDataAdapter(sqlPetani, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbPetani.DataSource = dt;
                    cbPetani.DisplayMember = "nama_petani";
                    cbPetani.ValueMember = "id_petani";
                }
            }

            // Tanaman
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sqlTanaman = "SELECT id_tanaman, nama_tanaman FROM tanaman";
                using (var da = new NpgsqlDataAdapter(sqlTanaman, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbTanaman.DataSource = dt;
                    cbTanaman.DisplayMember = "nama_tanaman";
                    cbTanaman.ValueMember = "id_tanaman";
                }
            }
        }

        private void LoadData()
        {
            var list = _repo.GetAll();   // ✅ panggil repository
            dataGridView1.DataSource = list;

            if (dataGridView1.Columns.Contains("IdPanen"))
                dataGridView1.Columns["IdPanen"].Visible = false;
            if (dataGridView1.Columns.Contains("IdPetani"))
                dataGridView1.Columns.Remove("IdPetani");
            if (dataGridView1.Columns.Contains("IdTanaman"))
                dataGridView1.Columns.Remove("IdTanaman");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            var panen = new Panen
            {
                IdPetani = Convert.ToInt32(cbPetani.SelectedValue),
                IdTanaman = Convert.ToInt32(cbTanaman.SelectedValue),
                TanggalPanen = dtTanggal.Value,
                HasilPanenKg = Convert.ToDecimal(txtHasil.Text),
                Kualitas = txtKualitas.Text
            };
            _repo.Add(panen);
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var panen = (Panen)dataGridView1.CurrentRow.DataBoundItem;

                panen.IdPetani = Convert.ToInt32(cbPetani.SelectedValue);
                panen.IdTanaman = Convert.ToInt32(cbTanaman.SelectedValue);
                panen.TanggalPanen = dtTanggal.Value;
                panen.HasilPanenKg = Convert.ToDecimal(txtHasil.Text);
                panen.Kualitas = txtKualitas.Text;

                _repo.Update(panen);
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var panen = (Panen)dataGridView1.CurrentRow.DataBoundItem;
                _repo.Delete(panen.IdPanen);
                LoadData();
            }
        }

        private void LoadPanen()
        {
            var repo = new PanenRepository(Database.ConnString);
            dataGridView1.DataSource = repo.GetAll();   // tampilkan data panen biasa
        }

        private void LoadLaporanPanen()
        {
            var repo = new PanenRepository(Database.ConnString);
            dataGridView1.DataSource = repo.GetLaporanPanen();   // tampilkan data dari VIEW
        }
        private void btnLog_Click(object sender, EventArgs e)
        {
            if (btnLog.Text == "Lihat Log")
            {
                dataGridView1.DataSource = _repo.GetLogAktivitas();
                btnLog.Text = "Kembali Data";
            }
            else
            {
                dataGridView1.DataSource = _repo.GetAll();
                btnLog.Text = "Lihat Log";
            }
        }

    }
}
