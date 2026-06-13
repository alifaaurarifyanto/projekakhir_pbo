namespace projekakhir_pbo.UserControls
{
    partial class UcPetani
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtNama;
        private TextBox txtAlamat;
        private Button btnTambah;
        private Button btnHapus;
        private Button btnUpdate;
        private DataGridView dataGridView1;

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.txtNama = new TextBox();
            this.txtAlamat = new TextBox();
            this.btnTambah = new Button();
            this.btnHapus = new Button();
            this.btnUpdate = new Button();
            this.dataGridView1 = new DataGridView();

            // Label Title
            this.lblTitle.Text = "Data Petani";
            this.lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.AutoSize = true;

            // TextBox Nama
            this.txtNama.PlaceholderText = "Nama Petani";
            this.txtNama.Location = new Point(20, 60);
            this.txtNama.Width = 200;

            // TextBox Alamat
            this.txtAlamat.PlaceholderText = "Alamat Petani";
            this.txtAlamat.Location = new Point(20, 100);
            this.txtAlamat.Width = 200;

            // Button Tambah
            this.btnTambah.Text = "Tambah";
            this.btnTambah.Location = new Point(250, 60);
            this.btnTambah.Click += new EventHandler(this.btnTambah_Click);

            // Button Update
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new Point(250, 100);
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            // Button Hapus
            this.btnHapus.Text = "Hapus";
            this.btnHapus.Location = new Point(250, 140);
            this.btnHapus.Click += new EventHandler(this.btnHapus_Click);

            // DataGridView
            this.dataGridView1.Location = new Point(20, 180);
            this.dataGridView1.Size = new Size(500, 250);
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // UserControl
            this.Controls.Add(lblTitle);
            this.Controls.Add(txtNama);
            this.Controls.Add(txtAlamat);
            this.Controls.Add(btnTambah);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnHapus);
            this.Controls.Add(dataGridView1);
            this.Size = new Size(600, 450);
        }
    }
}
