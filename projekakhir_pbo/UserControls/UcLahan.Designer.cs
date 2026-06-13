namespace projekakhir_pbo.UserControls
{
    partial class UcLahan
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtNama;
        private TextBox txtLokasi;
        private Button btnTambah;
        private Button btnUpdate;
        private Button btnHapus;
        private DataGridView dataGridView1;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtNama = new TextBox();
            txtLokasi = new TextBox();
            btnTambah = new Button();
            btnUpdate = new Button();
            btnHapus = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(141, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Data Lahan";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(20, 60);
            txtNama.Name = "txtNama";
            txtNama.PlaceholderText = "Nama Lahan";
            txtNama.Size = new Size(200, 27);
            txtNama.TabIndex = 1;
            // 
            // txtLokasi
            // 
            txtLokasi.Location = new Point(20, 100);
            txtLokasi.Name = "txtLokasi";
            txtLokasi.PlaceholderText = "Lokasi Lahan";
            txtLokasi.Size = new Size(200, 27);
            txtLokasi.TabIndex = 2;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(250, 60);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(91, 34);
            btnTambah.TabIndex = 3;
            btnTambah.Text = "Tambah";
            btnTambah.Click += btnTambah_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(250, 100);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(91, 27);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(250, 140);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(91, 25);
            btnHapus.TabIndex = 5;
            btnHapus.Text = "Hapus";
            btnHapus.Click += btnHapus_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Location = new Point(20, 180);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(500, 250);
            dataGridView1.TabIndex = 6;
            // 
            // UcLahan
            // 
            Controls.Add(lblTitle);
            Controls.Add(txtNama);
            Controls.Add(txtLokasi);
            Controls.Add(btnTambah);
            Controls.Add(btnUpdate);
            Controls.Add(btnHapus);
            Controls.Add(dataGridView1);
            Name = "UcLahan";
            Size = new Size(600, 450);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
