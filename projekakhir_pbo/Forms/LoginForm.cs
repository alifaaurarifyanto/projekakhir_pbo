using Npgsql;
using projekakhir_pbo.UserControls;
using System;
using System.Windows.Forms;

namespace projekakhir_pbo
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private int GetRoleId(string username, string password)
        {
            try
            {
                using (var conn = new NpgsqlConnection(
                    "Host=localhost;Port=5433;Database=projek_AgroHarvest;Username=postgres;Password=1"))
                {
                    conn.Open();

                    string sql = "SELECT id_role FROM users WHERE username=@user AND password=@pass";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        var result = cmd.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int roleId))
                        {
                            return roleId; // roleId valid
                        }
                        else
                        {
                            return -1; // login gagal
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat login: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            int roleId = GetRoleId(username, password);

            panelMain.Controls.Clear();

            if (roleId == 1) // Admin
            {
                UcAdmin uc = new UcAdmin(username);
                uc.Dock = DockStyle.Fill;
                panelMain.Controls.Add(uc);
            }
            else if (roleId == 2) // Manager
            {
                UcManager uc = new UcManager(username);
                uc.Dock = DockStyle.Fill;
                panelMain.Controls.Add(uc);
            }
            else if (roleId == 3) // Staff
            {
                UcStaff uc = new UcStaff(username);
                uc.Dock = DockStyle.Fill;
                panelMain.Controls.Add(uc);
            }
            else
            {
                MessageBox.Show("Username atau password salah!",
                                "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
