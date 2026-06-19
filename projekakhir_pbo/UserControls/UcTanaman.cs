using projekakhir_pbo.Models;
using projekakhir_pbo.Repositories;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcTanaman : UserControl
    {
        private readonly TanamanRepository _repo;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowAdd { get; set; } = true;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowEdit { get; set; } = true;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowDelete { get; set; } = true;

        public UcTanaman()
        {
            InitializeComponent();
            _repo = new TanamanRepository(Database.ConnString);
            LoadData();
            this.BackColor = Color.ForestGreen;

            btnTambah.Visible = AllowAdd;
            btnEdit.Visible = AllowEdit;
            btnHapus.Visible = AllowDelete;
        }

        public UcTanaman(int roleId) : this()
        {
            if (roleId == 1) //admin
            {
                dataGridView1.Columns["IdTanaman"].Visible = false;

            }
            if (roleId == 2) // Manager
            {
                btnTambah.Visible = false;
                btnEdit.Visible = false;
                btnHapus.Visible = false;
            }
            else if (roleId == 3) // Staff
            {
                this.Enabled = false;
                MessageBox.Show("Staff tidak memiliki akses ke menu Tanaman.");
            }
        }

        private void LoadData()
        {
            var list = _repo.GetAll();
            dataGridView1.DataSource = list;

            if (dataGridView1.Columns.Contains("IdTanaman"))
                dataGridView1.Columns.Remove("IdTanaman");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!AllowAdd) return;

            var tanaman = new Tanaman
            {
                NamaTanaman = txtNama.Text,
                JenisTanaman = txtJenis.Text,
                UmurPanenHari = Convert.ToInt32(txtUmur.Text)
            };
            _repo.Add(tanaman);
            LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!AllowEdit) return;
            if (dataGridView1.CurrentRow != null)
            {
                var tanaman = (Tanaman)dataGridView1.CurrentRow.DataBoundItem;

                tanaman.NamaTanaman = txtNama.Text;
                tanaman.JenisTanaman = txtJenis.Text;
                tanaman.UmurPanenHari = Convert.ToInt32(txtUmur.Text);

                _repo.Update(tanaman);
                LoadData();
            }
        }


        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!AllowDelete) return;
            if (dataGridView1.CurrentRow != null)

            {
                var tanaman = (Tanaman)dataGridView1.CurrentRow.DataBoundItem;
                int id = tanaman.IdTanaman;

                _repo.Delete(id);
                LoadData();
            }
        }

    }
}
