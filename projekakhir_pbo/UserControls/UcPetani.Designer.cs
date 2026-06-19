namespace projekakhir_pbo.UserControls 
{
    partial class UcPetani
    {
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtAlamat;
        private System.Windows.Forms.TextBox txtNoHp;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cmbKelurahan;
        private System.Windows.Forms.ComboBox cmbKecamatan;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            txtNama = new TextBox();
            txtAlamat = new TextBox();
            txtNoHp = new TextBox();
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            cmbKelurahan = new ComboBox();
            lblTitle = new Label();
            cmbKecamatan = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Location = new Point(20, 177);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(916, 394);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(20, 50);
            txtNama.Name = "txtNama";
            txtNama.PlaceholderText = "Nama Petani";
            txtNama.Size = new Size(143, 27);
            txtNama.TabIndex = 2;
            // 
            // txtAlamat
            // 
            txtAlamat.Location = new Point(20, 80);
            txtAlamat.Name = "txtAlamat";
            txtAlamat.PlaceholderText = "Alamat";
            txtAlamat.Size = new Size(143, 27);
            txtAlamat.TabIndex = 3;
            // 
            // txtNoHp
            // 
            txtNoHp.Location = new Point(20, 143);
            txtNoHp.Name = "txtNoHp";
            txtNoHp.PlaceholderText = "No HP";
            txtNoHp.Size = new Size(143, 27);
            txtNoHp.TabIndex = 4;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.White;
            btnTambah.Location = new Point(250, 50);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(94, 27);
            btnTambah.TabIndex = 5;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.White;
            btnEdit.Location = new Point(250, 80);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 27);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.White;
            btnHapus.Location = new Point(250, 110);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(94, 27);
            btnHapus.TabIndex = 7;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // cmbKelurahan
            // 
            cmbKelurahan.Location = new Point(20, 109);
            cmbKelurahan.Name = "cmbKelurahan";
            cmbKelurahan.Size = new Size(200, 28);
            cmbKelurahan.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1111, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Data Petani";
            lblTitle.Click += lblTitle_Click;
            // 
            // cmbKecamatan
            // 
            cmbKecamatan.Location = new Point(20, 109);
            cmbKecamatan.Name = "cmbKecamatan";
            cmbKecamatan.Size = new Size(200, 28);
            cmbKecamatan.TabIndex = 0;
            // 
            // UcPetani
            // 
            BackColor = Color.ForestGreen;
            Controls.Add(cmbKelurahan);
            Controls.Add(lblTitle);
            Controls.Add(dataGridView1);
            Controls.Add(txtNama);
            Controls.Add(txtAlamat);
            Controls.Add(txtNoHp);
            Controls.Add(btnTambah);
            Controls.Add(btnEdit);
            Controls.Add(btnHapus);
            Name = "UcPetani";
            Size = new Size(1111, 616);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
