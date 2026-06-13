using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace projekakhir_pbo
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT id_role FROM users WHERE username=@u AND password=@p";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                    var role = cmd.ExecuteScalar();

                    if (role != null)
                    {
                        int roleId = Convert.ToInt32(role);
                        this.Hide();
                        Dashboard dash = new Dashboard(roleId, txtUsername.Text);
                        dash.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah!");
                    }
                }
            }
        }
    }
}
