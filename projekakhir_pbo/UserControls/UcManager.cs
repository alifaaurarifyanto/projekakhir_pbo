using System;
using System.Windows.Forms;
using System.Drawing;

namespace projekakhir_pbo.UserControls
{
    public partial class UcManager : UserControl
    {
        public UcManager()
        {
            InitializeComponent();
            this.BackColor = Color.ForestGreen;
        }

        public UcManager(string username) : this()
        {
            lblTitle.Text = $"Selamat Datang, Manager AgroHarvest ({username})";

            // Default tampilan langsung ke Panen
            panelContent.Controls.Clear();
            UcPanen uc = new UcPanen(2); // Manager = roleId 2
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
        }

        private void btnPanen_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcPanen uc = new UcPanen(2); // Manager view-only
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);

            // set judul
            lblTitle.Text = "Data Panen";
        }

        private void btnChart_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcChartPanen uc = new UcChartPanen();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);

            // set judul
            lblTitle.Text = "Chart Panen";
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Balik ke LoginForm
            var loginForm = new LoginForm();
            loginForm.StartPosition = FormStartPosition.CenterScreen;
            loginForm.Show();

            // Tutup form parent (dashboard Manager)
            Form parentForm = this.FindForm();
            parentForm?.Hide();
        }

    }
}
