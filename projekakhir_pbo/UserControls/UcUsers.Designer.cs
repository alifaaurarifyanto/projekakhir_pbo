namespace projekakhir_pbo.UserControls
{
    partial class UcUsers
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtNama;
        private ComboBox cbRole;
        private Button btnTambah;
        private Button btnUpdate;
        private Button btnHapus;
        private DataGridView dataGridView1;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtNama = new TextBox();
            cbRole = new ComboBox();
            btnTambah = new Button();
            btnUpdate = new Button();
            btnHapus = new Button();
            dataGridView1 = new DataGridView();
            txtNama_Lengkap = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(217, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manajemen Users";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(20, 100);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(200, 27);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(20, 133);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(200, 27);
            txtPassword.TabIndex = 2;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(0, 0);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(100, 27);
            txtNama.TabIndex = 0;
            // 
            // cbRole
            // 
            cbRole.Location = new Point(20, 166);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(200, 28);
            cbRole.TabIndex = 3;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(250, 60);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(86, 27);
            btnTambah.TabIndex = 4;
            btnTambah.Text = "Tambah";
            btnTambah.Click += btnTambah_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(250, 100);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(86, 27);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(250, 140);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(86, 28);
            btnHapus.TabIndex = 6;
            btnHapus.Text = "Hapus";
            btnHapus.Click += btnHapus_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Location = new Point(20, 200);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(500, 250);
            dataGridView1.TabIndex = 7;
            // 
            // txtNama_Lengkap
            // 
            txtNama_Lengkap.Location = new Point(20, 67);
            txtNama_Lengkap.Name = "txtNama_Lengkap";
            txtNama_Lengkap.PlaceholderText = "Nama Lengkap";
            txtNama_Lengkap.Size = new Size(200, 27);
            txtNama_Lengkap.TabIndex = 8;
            // 
            // UcUsers
            // 
            Controls.Add(txtNama_Lengkap);
            Controls.Add(lblTitle);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(cbRole);
            Controls.Add(btnTambah);
            Controls.Add(btnUpdate);
            Controls.Add(btnHapus);
            Controls.Add(dataGridView1);
            Name = "UcUsers";
            Size = new Size(600, 500);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtNama_Lengkap;
    }
}