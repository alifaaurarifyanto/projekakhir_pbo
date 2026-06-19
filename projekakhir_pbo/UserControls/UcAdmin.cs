using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcAdmin : UserControl
    {
        private string username;

        public UcAdmin(string username)
        {
            InitializeComponent();
            this.username = username;
            lblWelcome.Text = $"Selamat Datang, Admin AgroHarvest ({username})";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.StartPosition = FormStartPosition.CenterScreen;
            loginForm.Show();

            // Sembunyikan form dashboard (Admin/Manager/Staff)
            Form parentForm = this.FindForm();
            parentForm?.Hide();   
        }


        // tombol Petani
        private void btnPetani_Click_1(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            var uc = new UcPetani();
            uc.Dock = DockStyle.Fill;

            Button btnKembali = new Button { Text = "Kembali", Dock = DockStyle.Top };
            btnKembali.Click += (s, ev) => { panelMain.Controls.Clear(); };
            panelMain.Controls.Add(btnKembali);

            panelMain.Controls.Add(uc);
        }

        // tombol Tanaman
        private void btnTanaman_Click_1(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            var uc = new UcTanaman();
            uc.Dock = DockStyle.Fill;

            Button btnKembali = new Button { Text = "Kembali", Dock = DockStyle.Top };
            btnKembali.Click += (s, ev) => { panelMain.Controls.Clear(); };
            panelMain.Controls.Add(btnKembali);

            panelMain.Controls.Add(uc);
        }

        // tombol Lahan
        private void btnLahan_Click_1(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            var uc = new UcLahan();
            uc.Dock = DockStyle.Fill;

            Button btnKembali = new Button { Text = "Kembali", Dock = DockStyle.Top };
            btnKembali.Click += (s, ev) => { panelMain.Controls.Clear(); };
            panelMain.Controls.Add(btnKembali);

            panelMain.Controls.Add(uc);
        }

        // tombol Users
        private void btnUser_Click_1(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            var uc = new UcUsers();
            uc.Dock = DockStyle.Fill;

            Button btnKembali = new Button { Text = "Kembali", Dock = DockStyle.Top };
            btnKembali.Click += (s, ev) => { panelMain.Controls.Clear(); };
            panelMain.Controls.Add(btnKembali);

            panelMain.Controls.Add(uc);
        }

        // tombol Data Panen → diarahkan ke UcPanen (DGV)
        private void btnPanen_Click_1(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            var uc = new UcPanen();   // ✅ sekarang ke DataGridView
            uc.Dock = DockStyle.Fill;

            Button btnKembali = new Button { Text = "Kembali", Dock = DockStyle.Top };
            btnKembali.Click += (s, ev) => { panelMain.Controls.Clear(); };
            panelMain.Controls.Add(btnKembali);

            panelMain.Controls.Add(uc);
        }

        // tombol Chart Panen → tetap ke UcChartPanen (grafik)
        private void btnChart_Click_1(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            var uc = new UcChartPanen(); // UC khusus chart panen
            uc.Dock = DockStyle.Fill;

            Button btnKembali = new Button { Text = "Kembali", Dock = DockStyle.Top };
            btnKembali.Click += (s, ev) => { panelMain.Controls.Clear(); };
            panelMain.Controls.Add(btnKembali);

            panelMain.Controls.Add(uc);
        }
    }
}
