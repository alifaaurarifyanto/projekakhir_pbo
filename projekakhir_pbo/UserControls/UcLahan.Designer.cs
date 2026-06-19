using System.Drawing;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    partial class UcLahan
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNamaLahan;
        private TextBox txtLuasLahan;
        private ComboBox cmbPetani;
        private TextBox txtJalan;
        private ComboBox cmbKelurahan;   // ✅ ComboBox Kelurahan
        private Button btnTambah;
        private Button btnEdit;
        private Button btnHapus;
        private DataGridView dataGridView1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNamaLahan = new TextBox
            {
                Location = new Point(20, 60),
                Size = new Size(200, 27),
                PlaceholderText = "Nama Lahan"
            };

            this.txtLuasLahan = new TextBox
            {
                Location = new Point(20, 100),
                Size = new Size(200, 27),
                PlaceholderText = "Luas Lahan (m²)"
            };

            this.cmbPetani = new ComboBox
            {
                Location = new Point(250, 60),
                Size = new Size(200, 27),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            this.txtJalan = new TextBox
            {
                Location = new Point(250, 100),
                Size = new Size(200, 27),
                PlaceholderText = "Jalan"
            };

            this.cmbKelurahan = new ComboBox
            {
                Location = new Point(250, 140),
                Size = new Size(200, 27),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            this.btnTambah = new Button
            {
                Location = new Point(480, 60),
                Size = new Size(91, 34),
                Text = "Tambah"
            };
            this.btnEdit = new Button
            {
                Location = new Point(480, 100),
                Size = new Size(91, 34),
                Text = "Edit"
            };
            this.btnHapus = new Button
            {
                Location = new Point(480, 140),
                Size = new Size(91, 34),
                Text = "Hapus"
            };

            this.dataGridView1 = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(970, 320),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true
            };

            // Event handler tombol
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);

            // Tambahkan ke Controls
            this.Controls.Add(this.txtNamaLahan);
            this.Controls.Add(this.txtLuasLahan);
            this.Controls.Add(this.cmbPetani);
            this.Controls.Add(this.txtJalan);
            this.Controls.Add(this.cmbKelurahan);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.dataGridView1);

            this.Name = "UcLahan";
            this.Size = new Size(1020, 550);
        }
    }
}
