namespace projekakhir_pbo.UserControls
{
    partial class UcUsers
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cbRole;
        private Button btnTambah;
        private Button btnUpdate;
        private Button btnHapus;
        private DataGridView dataGridView1;

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.cbRole = new ComboBox();
            this.btnTambah = new Button();
            this.btnUpdate = new Button();
            this.btnHapus = new Button();
            this.dataGridView1 = new DataGridView();

            // Label Title
            this.lblTitle.Text = "Manajemen Users";
            this.lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.AutoSize = true;

            // Username
            this.txtUsername.PlaceholderText = "Username";
            this.txtUsername.Location = new Point(20, 60);
            this.txtUsername.Width = 200;

            // Password
            this.txtPassword.PlaceholderText = "Password";
            this.txtPassword.Location = new Point(20, 100);
            this.txtPassword.Width = 200;

            // Role
            this.cbRole.Location = new Point(20, 140);
            this.cbRole.Width = 200;

            // Buttons
            this.btnTambah.Text = "Tambah";
            this.btnTambah.Location = new Point(250, 60);
            this.btnTambah.Click += new EventHandler(this.btnTambah_Click);

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new Point(250, 100);
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnHapus.Text = "Hapus";
            this.btnHapus.Location = new Point(250, 140);
            this.btnHapus.Click += new EventHandler(this.btnHapus_Click);

            // DataGridView
            this.dataGridView1.Location = new Point(20, 200);
            this.dataGridView1.Size = new Size(500, 250);
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // UserControl
            this.Controls.Add(lblTitle);
            this.Controls.Add(txtUsername);
            this.Controls.Add(txtPassword);
            this.Controls.Add(cbRole);
            this.Controls.Add(btnTambah);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnHapus);
            this.Controls.Add(dataGridView1);
            this.Size = new Size(600, 500);
        }
    }
}
