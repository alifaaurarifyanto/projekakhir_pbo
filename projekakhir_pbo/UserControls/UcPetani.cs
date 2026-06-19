using Npgsql;
using projekakhir_pbo.Models;
using projekakhir_pbo.Repositories;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcPetani : UserControl
    {
        private readonly PetaniRepository _repo;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowAdd { get; set; } = true;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowEdit { get; set; } = true;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowDelete { get; set; } = true;

        // 🔧 Constructor default
        public UcPetani()
        {
            InitializeComponent();
            _repo = new PetaniRepository(Database.ConnString);
            LoadKelurahan();
            LoadKecamatan();
            this.Load += UcPetani_Load;
            this.BackColor = Color.ForestGreen;
        }

        // 🔧 Constructor dengan roleId
        public UcPetani(int roleId) : this()
        {
            if (roleId == 2) // Manager
            {
                btnTambah.Visible = false;
                btnEdit.Visible = false;
                btnHapus.Visible = false;
            }
            else if (roleId == 3) // Staff
            {
                btnTambah.Visible = false;
                btnEdit.Visible = false;
                btnHapus.Visible = false;
                txtNama.Visible = false;
                txtNoHp.Visible = false;
                txtAlamat.Visible = false;
                cmbKelurahan.Visible = false;
                cmbKecamatan.Visible = false;
            }
        }

        private void UcPetani_Load(object sender, EventArgs e)
        {
            LoadData();
            btnTambah.Enabled = AllowAdd;
            btnEdit.Enabled = AllowEdit;
            btnHapus.Enabled = AllowDelete;
        }

        private void LoadData()
        {
            var list = _repo.GetAll();

            dataGridView1.DataSource = list;

            if (dataGridView1.Columns.Contains("IdPetani"))
                dataGridView1.Columns["IdPetani"].Visible = false;
            if (dataGridView1.Columns.Contains("IdAlamat"))
                dataGridView1.Columns.Remove("IdAlamat");
            if (dataGridView1.Columns.Contains("IdKelurahan"))
                dataGridView1.Columns.Remove("IdKelurahan");
            if (dataGridView1.Columns.Contains("IdKecamatan"))
                dataGridView1.Columns.Remove("IdKecamatan");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
        }

        private void LoadKelurahan()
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

        private void LoadKecamatan()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT id_kecamatan, kecamatan FROM kecamatan ORDER BY kecamatan ASC";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbKecamatan.DataSource = dt;
                    cmbKecamatan.DisplayMember = "kecamatan";
                    cmbKecamatan.ValueMember = "id_kecamatan";
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!AllowAdd) return;

            var petani = new Petani
            {
                NamaPetani = txtNama.Text,
                NoHp = txtNoHp.Text,
                Jalan = txtAlamat.Text,
                IdKelurahan = Convert.ToInt32(cmbKelurahan.SelectedValue)
            };
            _repo.Add(petani);
            LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!AllowEdit) return;
            if (dataGridView1.CurrentRow != null)
            {
                var petani = (Petani)dataGridView1.CurrentRow.DataBoundItem;

                petani.NamaPetani = txtNama.Text;
                petani.NoHp = txtNoHp.Text;
                petani.Jalan = txtAlamat.Text;
                petani.IdKelurahan = Convert.ToInt32(cmbKelurahan.SelectedValue);
                petani.IdKecamatan = Convert.ToInt32(cmbKecamatan.SelectedValue);

                _repo.Update(petani);
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!AllowDelete) return;
            if (dataGridView1.CurrentRow != null)
            {
                var petani = (Petani)dataGridView1.CurrentRow.DataBoundItem;
                _repo.Delete(petani.IdPetani);
                LoadData();
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            
        }

    }
}