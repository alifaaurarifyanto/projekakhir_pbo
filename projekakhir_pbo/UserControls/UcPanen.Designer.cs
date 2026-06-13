namespace projekakhir_pbo.UserControls
{
    partial class UcPanen
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private ComboBox cbLahan;
        private ComboBox cbTanaman;
        private DateTimePicker dtTanggal;
        private TextBox txtHasil;
        private TextBox txtKualitas;
        private Button btnTambah;
        private Button btnUpdate;
        private Button btnHapus;
        private DataGridView dataGridView1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPanen;

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.cbLahan = new ComboBox();
            this.cbTanaman = new ComboBox();
            this.dtTanggal = new DateTimePicker();
            this.txtHasil = new TextBox();
            this.txtKualitas = new TextBox();
            this.btnTambah = new Button();
            this.btnUpdate = new Button();
            this.btnHapus = new Button();
            this.dataGridView1 = new DataGridView();
            this.chartPanen = new System.Windows.Forms.DataVisualization.Charting.Chart();

            // Label Title
            this.lblTitle.Text = "Data Panen";
            this.lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.AutoSize = true;

            // ComboBox Lahan
            this.cbLahan.Location = new Point(20, 60);
            this.cbLahan.Width = 200;

            // ComboBox Tanaman
            this.cbTanaman.Location = new Point(20, 100);
            this.cbTanaman.Width = 200;

            // DateTimePicker Tanggal
            this.dtTanggal.Location = new Point(20, 140);
            this.dtTanggal.Width = 200;

            // TextBox Hasil Panen
            this.txtHasil.PlaceholderText = "Hasil Panen (kg)";
            this.txtHasil.Location = new Point(20, 180);
            this.txtHasil.Width = 200;

            // TextBox Kualitas
            this.txtKualitas.PlaceholderText = "Kualitas Panen";
            this.txtKualitas.Location = new Point(20, 220);
            this.txtKualitas.Width = 200;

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
            this.dataGridView1.Location = new Point(20, 260);
            this.dataGridView1.Size = new Size(500, 200);
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Chart Panen
            this.chartPanen.Location = new Point(20, 480);
            this.chartPanen.Size = new Size(500, 200);

            // UserControl
            this.Controls.Add(lblTitle);
            this.Controls.Add(cbLahan);
            this.Controls.Add(cbTanaman);
            this.Controls.Add(dtTanggal);
            this.Controls.Add(txtHasil);
            this.Controls.Add(txtKualitas);
            this.Controls.Add(btnTambah);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnHapus);
            this.Controls.Add(dataGridView1);
            this.Controls.Add(chartPanen);
            this.Size = new Size(600, 720);
        }
    }
}
