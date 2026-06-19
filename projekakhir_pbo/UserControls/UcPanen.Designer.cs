namespace projekakhir_pbo.UserControls
{
    partial class UcPanen
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox cbPetani;   // ✅ ganti dari cbLahan ke cbPetani
        private System.Windows.Forms.ComboBox cbTanaman;
        private System.Windows.Forms.DateTimePicker dtTanggal;
        private System.Windows.Forms.TextBox txtHasil;
        private System.Windows.Forms.TextBox txtKualitas;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.DataGridView dgvLogAktivitas;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cbPetani = new System.Windows.Forms.ComboBox();   
            this.cbTanaman = new System.Windows.Forms.ComboBox();
            this.dtTanggal = new System.Windows.Forms.DateTimePicker();
            this.txtHasil = new System.Windows.Forms.TextBox();
            this.txtKualitas = new System.Windows.Forms.TextBox();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // DataGridView
            this.dataGridView1.Location = new System.Drawing.Point(20, 200);
            this.dataGridView1.Size = new System.Drawing.Size(800, 220);
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ReadOnly = true;

            // ComboBox Petani
            this.cbPetani.Location = new System.Drawing.Point(20, 20);
            this.cbPetani.Size = new System.Drawing.Size(200, 24);

            // ComboBox Tanaman
            this.cbTanaman.Location = new System.Drawing.Point(240, 20);
            this.cbTanaman.Size = new System.Drawing.Size(200, 24);

            // DateTimePicker
            this.dtTanggal.Location = new System.Drawing.Point(460, 20);
            this.dtTanggal.Size = new System.Drawing.Size(200, 24);

            // TextBox Hasil
            this.txtHasil.Location = new System.Drawing.Point(20, 60);
            this.txtHasil.Size = new System.Drawing.Size(200, 24);
            this.txtHasil.PlaceholderText = "Hasil Panen (kg)";

            // TextBox Kualitas
            this.txtKualitas.Location = new System.Drawing.Point(240, 60);
            this.txtKualitas.Size = new System.Drawing.Size(200, 24);
            this.txtKualitas.PlaceholderText = "Kualitas";

            // Buttons
            this.btnTambah.Location = new System.Drawing.Point(20, 100);
            this.btnTambah.Size = new System.Drawing.Size(100, 30);
            this.btnTambah.Text = "Tambah";
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);

            this.btnUpdate.Location = new System.Drawing.Point(140, 100);
            this.btnUpdate.Size = new System.Drawing.Size(100, 30);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnHapus.Location = new System.Drawing.Point(260, 100);
            this.btnHapus.Size = new System.Drawing.Size(100, 30);
            this.btnHapus.Text = "Hapus";
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);

            this.btnLog.Location = new System.Drawing.Point(380, 100);
            this.btnLog.Size = new System.Drawing.Size(120, 30);
            this.btnLog.Text = "Lihat Log";
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);

            // UcPanen
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cbPetani);   // ✅ tambahkan ke Controls
            this.Controls.Add(this.cbTanaman);
            this.Controls.Add(this.dtTanggal);
            this.Controls.Add(this.txtHasil);
            this.Controls.Add(this.txtKualitas);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnLog);

            this.Size = new System.Drawing.Size(1100, 450);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
