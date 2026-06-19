using Npgsql;
using projekakhir_pbo.Models;
using projekakhir_pbo.Repositories;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace projekakhir_pbo.UserControls
{
    public partial class UcUsers : UserControl
    {
        private readonly UserRepository _repo;

        public UcUsers()
        {
            InitializeComponent();
            _repo = new UserRepository(Database.ConnString);
            LoadData();
            LoadRoles();
            this.BackColor = Color.ForestGreen;
        }

        public UcUsers(int roleId) : this()
        {
            if (roleId == 2 || roleId == 3) // Manager & Staff
            {
                this.Enabled = false;
                MessageBox.Show("Menu User hanya untuk Admin.");
            }
        }

        private void LoadData()
        {
            var list = _repo.GetAll();
            dataGridView1.DataSource = list;

            if (dataGridView1.Columns.Contains("IdUser"))
                dataGridView1.Columns["IdUser"].Visible = false;
            if (dataGridView1.Columns.Contains("Password"))
                dataGridView1.Columns.Remove("Password"); // jangan tampilkan password

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
        }

        private void LoadRoles()
        {
            using (var conn = new NpgsqlConnection(Database.ConnString))
            {
                conn.Open();
                string sql = "SELECT id_role, nama_role FROM role";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cbRole.DataSource = dt;
                    cbRole.DisplayMember = "nama_role";
                    cbRole.ValueMember = "id_role";
                }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            var user = new User
            {
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                IdRole = Convert.ToInt32(cbRole.SelectedValue),
                NamaLengkap = txtNama_Lengkap.Text
            };
            _repo.Add(user);
            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var user = (User)dataGridView1.CurrentRow.DataBoundItem;

                user.Username = txtUsername.Text;
                user.Password = txtPassword.Text;
                user.IdRole = Convert.ToInt32(cbRole.SelectedValue);
                user.NamaLengkap = txtNama_Lengkap.Text;

                _repo.Update(user);
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var user = (User)dataGridView1.CurrentRow.DataBoundItem;
                _repo.Delete(user.IdUser);
                LoadData();
            }
        }
    }
}
