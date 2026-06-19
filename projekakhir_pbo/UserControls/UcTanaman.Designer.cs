namespace projekakhir_pbo.UserControls
{
    partial class UcTanaman
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtJenis;
        private System.Windows.Forms.TextBox txtUmur;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            txtNama = new TextBox();
            txtJenis = new TextBox();
            txtUmur = new TextBox();
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Dock = DockStyle.Top;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(667, 200);
            dataGridView1.TabIndex = 0;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(10, 210);
            txtNama.Name = "txtNama";
            txtNama.PlaceholderText = "Nama Tanaman";
            txtNama.Size = new Size(131, 27);
            txtNama.TabIndex = 1;
            // 
            // txtJenis
            // 
            txtJenis.Location = new Point(10, 240);
            txtJenis.Name = "txtJenis";
            txtJenis.PlaceholderText = "Jenis Tanaman";
            txtJenis.Size = new Size(131, 27);
            txtJenis.TabIndex = 2;
            // 
            // txtUmur
            // 
            txtUmur.Location = new Point(10, 270);
            txtUmur.Name = "txtUmur";
            txtUmur.PlaceholderText = "Umur Panen (hari)";
            txtUmur.Size = new Size(131, 27);
            txtUmur.TabIndex = 3;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(10, 310);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(75, 38);
            btnTambah.TabIndex = 4;
            btnTambah.Text = "Tambah";
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(100, 310);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 38);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(190, 310);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(82, 38);
            btnHapus.TabIndex = 6;
            btnHapus.Text = "Hapus";
            btnHapus.Click += btnHapus_Click;
            // 
            // UcTanaman
            // 
            Controls.Add(dataGridView1);
            Controls.Add(txtNama);
            Controls.Add(txtJenis);
            Controls.Add(txtUmur);
            Controls.Add(btnTambah);
            Controls.Add(btnEdit);
            Controls.Add(btnHapus);
            Name = "UcTanaman";
            Size = new Size(667, 400);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
