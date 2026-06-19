using System;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcStaff : UserControl
    {
        public UcStaff()
        {
            InitializeComponent();
        }

        public UcStaff(string username) : this()
        {
            lblWelcome.Text = $"Selamat Datang, Staff AgroHarvest ({username})";
        }

        private void btnPetani_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcPetani uc = new UcPetani(3); // Staff view-only
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
            lblTitle.Text = "Data Petani";
        }

        private void btnLahan_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcLahan uc = new UcLahan(3); // Staff view + add
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
            lblTitle.Text = "Data Lahan";
        }

        private void btnPanen_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcPanen uc = new UcPanen(3); // Staff full CRUD
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
            lblTitle.Text = "Data Panen";
        }

        private void btnTanaman_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcTanaman uc = new UcTanaman(3); // Staff view-only
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
            lblTitle.Text = "Data Tanaman";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.StartPosition = FormStartPosition.CenterScreen;
            loginForm.Show();

            Form parentForm = this.FindForm();
            parentForm?.Hide(); // jangan Close biar balik ke login
        }

    }
}
