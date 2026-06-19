using Npgsql;
using projekakhir_pbo.Models;
using projekakhir_pbo.Repositories;
using System;
using System.Data;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcLahan : UserControl
    {
        private readonly LahanRepository _repo;

        public UcLahan()
        {
            InitializeComponent();
            _repo = new LahanRepository(Database.ConnString);
            LoadPetaniComboBox();
            LoadKelurahanComboBox();
            LoadData();
        }

        public UcLahan(int roleId) : this()
        {
            

            if (roleId == 2) // Manager
            {
                btnTambah.Enabled = false;
                btnEdit.Enabled = false;
                btnHapus.Enabled = false;
            }
            else if (roleId == 3) // Staff
            {
                btnTambah.Visible = false;
                btnEdit.Visible = false;
                btnHapus.Visible = false;

                txtNamaLahan.Visible = false;
                txtLuasLahan.Visible = false;
                cmbPetani.Visible = false;
                txtJalan.Visible = false;
                cmbKelurahan.Visible = false;
            }
        }

        private void LoadData()
        {
            var list = _repo.GetAll();
            dataGridView1.DataSource = list;

            if (dataGridView1.Columns.Contains("IdLahan"))
                dataGridView1.Columns["IdLahan"].Visible = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
        }

        private void LoadPetaniComboBox()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT id_petani, nama_petani FROM petani ORDER BY nama_petani ASC";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbPetani.DataSource = dt;
                    cmbPetani.DisplayMember = "nama_petani";
                    cmbPetani.ValueMember = "id_petani";
                }
            }
        }

        private void LoadKelurahanComboBox()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT id_kelurahan, kelurahan FROM kelurahan ORDER BY kelurahan ASC";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbKelurahan.DataSource = dt;
                    cmbKelurahan.DisplayMember = "kelurahan";
                    cmbKelurahan.ValueMember = "id_kelurahan";
                }
            }
        }


        private void btnTambah_Click(object sender, EventArgs e)
        {
            var lahan = new Lahan
            {
                IdPetani = Convert.ToInt32(cmbPetani.SelectedValue),
                IdAlamat = Convert.ToInt32(cmbKelurahan.SelectedValue),
                NamaLahan = txtNamaLahan.Text,
                LuasLahan = Convert.ToDecimal(txtLuasLahan.Text),
                Jalan = txtJalan.Text
            };
            _repo.Add(lahan);
            LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var lahan = (Lahan)dataGridView1.CurrentRow.DataBoundItem;

                lahan.IdPetani = Convert.ToInt32(cmbPetani.SelectedValue);
                lahan.IdAlamat = Convert.ToInt32(cmbKelurahan.SelectedValue);
                lahan.NamaLahan = txtNamaLahan.Text;
                lahan.LuasLahan = Convert.ToDecimal(txtLuasLahan.Text);
                lahan.Jalan = txtJalan.Text;

                _repo.Update(lahan);
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var lahan = (Lahan)dataGridView1.CurrentRow.DataBoundItem;
                _repo.Delete(lahan.IdLahan);
                LoadData();
            }
        }
    }
}
