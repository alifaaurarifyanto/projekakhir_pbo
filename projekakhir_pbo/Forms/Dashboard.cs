using projekakhir_pbo.UserControls;
using projekakhir_pbo.UserControls;
using System;
using System.Windows.Forms;

namespace projekakhir_pbo
{
    public partial class Dashboard : Form
    {
        private int roleId;
        private string username;

        public Dashboard(int roleId, string username)
        {
            InitializeComponent();
            this.roleId = roleId;
            this.username = username;

            // tampilkan sesuai role
            if (roleId == 1) // Admin
            {
                MessageBox.Show("Selamat datang Admin " + username);
            }
            else if (roleId == 2) // Manager
            {
                MessageBox.Show("Selamat datang Manager " + username);
            }
            else
            {
                MessageBox.Show("Selamat datang Staff " + username);
            }
        }

        private void btnPetani_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcPetani uc = new UcPetani();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
        }

        private void btnLahan_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcLahan uc = new UcLahan();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
        }

        private void btnPanen_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            UcPanen uc = new UcPanen();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
        }
    }
}
