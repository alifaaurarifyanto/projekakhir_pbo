namespace projekakhir_pbo.UserControls
{
    partial class UcAdmin
    {
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Button btnPetani;
        private System.Windows.Forms.Button btnLahan;
        private System.Windows.Forms.Button btnTanaman;
        private System.Windows.Forms.Button btnPanen;
        private System.Windows.Forms.Button btnChart;
        private System.Windows.Forms.Button btnLogout;

        private void InitializeComponent()
        {
            sidebar = new Panel();
            btnLogout = new Button();
            btnChart = new Button();
            btnPanen = new Button();
            btnUser = new Button();
            btnPetani = new Button();
            btnLahan = new Button();
            btnTanaman = new Button();
            btnDashboard = new Button();
            header = new Panel();
            lblWelcome = new Label();
            panelMain = new Panel();
            sidebar.SuspendLayout();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.ForestGreen;
            sidebar.Controls.Add(btnLogout);
            sidebar.Controls.Add(btnChart);
            sidebar.Controls.Add(btnPanen);
            sidebar.Controls.Add(btnUser);
            sidebar.Controls.Add(btnPetani);
            sidebar.Controls.Add(btnLahan);
            sidebar.Controls.Add(btnTanaman);
            sidebar.Controls.Add(btnDashboard);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(200, 584);
            sidebar.TabIndex = 2;
            // 
            // btnLogout
            // 
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Location = new Point(0, 544);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(200, 40);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click;
            // 
            // btnChart
            // 
            btnChart.Dock = DockStyle.Top;
            btnChart.FlatStyle = FlatStyle.Flat;
            btnChart.ForeColor = Color.White;
            btnChart.Location = new Point(0, 300);
            btnChart.Name = "btnChart";
            btnChart.Size = new Size(200, 50);
            btnChart.TabIndex = 1;
            btnChart.Text = "Chart Panen";
            btnChart.Click += btnChart_Click_1;
            // 
            // btnPanen
            // 
            btnPanen.Dock = DockStyle.Top;
            btnPanen.FlatStyle = FlatStyle.Flat;
            btnPanen.ForeColor = Color.White;
            btnPanen.Location = new Point(0, 250);
            btnPanen.Name = "btnPanen";
            btnPanen.Size = new Size(200, 50);
            btnPanen.TabIndex = 2;
            btnPanen.Text = "Data Panen";
            btnPanen.Click += btnPanen_Click_1;
            // 
            // btnUser
            // 
            btnUser.Dock = DockStyle.Top;
            btnUser.FlatStyle = FlatStyle.Flat;
            btnUser.ForeColor = Color.White;
            btnUser.Location = new Point(0, 200);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(200, 50);
            btnUser.TabIndex = 3;
            btnUser.Text = "Data User";
            btnUser.Click += btnUser_Click_1;
            // 
            // btnPetani
            // 
            btnPetani.Dock = DockStyle.Top;
            btnPetani.FlatStyle = FlatStyle.Flat;
            btnPetani.ForeColor = Color.White;
            btnPetani.Location = new Point(0, 150);
            btnPetani.Name = "btnPetani";
            btnPetani.Size = new Size(200, 50);
            btnPetani.TabIndex = 4;
            btnPetani.Text = "Data Petani";
            btnPetani.Click += btnPetani_Click_1;
            // 
            // btnLahan
            // 
            btnLahan.Dock = DockStyle.Top;
            btnLahan.FlatStyle = FlatStyle.Flat;
            btnLahan.ForeColor = Color.White;
            btnLahan.Location = new Point(0, 100);
            btnLahan.Name = "btnLahan";
            btnLahan.Size = new Size(200, 50);
            btnLahan.TabIndex = 5;
            btnLahan.Text = "Data Lahan";
            btnLahan.Click += btnLahan_Click_1;
            // 
            // btnTanaman
            // 
            btnTanaman.Dock = DockStyle.Top;
            btnTanaman.FlatStyle = FlatStyle.Flat;
            btnTanaman.ForeColor = Color.White;
            btnTanaman.Location = new Point(0, 50);
            btnTanaman.Name = "btnTanaman";
            btnTanaman.Size = new Size(200, 50);
            btnTanaman.TabIndex = 6;
            btnTanaman.Text = "Data Tanaman";
            btnTanaman.Click += btnTanaman_Click_1;
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(200, 50);
            btnDashboard.TabIndex = 7;
            btnDashboard.Text = "Dashboard";
            // 
            // header
            // 
            header.BackgroundImageLayout = ImageLayout.Stretch;
            header.Controls.Add(lblWelcome);
            header.Dock = DockStyle.Top;
            header.Location = new Point(200, 0);
            header.Name = "header";
            header.Size = new Size(925, 120);
            header.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(925, 120);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Selamat Datang, Admin AgroHarvest";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(200, 120);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(925, 464);
            panelMain.TabIndex = 0;
            // 
            // UcAdmin
            // 
            Controls.Add(panelMain);
            Controls.Add(header);
            Controls.Add(sidebar);
            Name = "UcAdmin";
            Size = new Size(1125, 584);
            sidebar.ResumeLayout(false);
            header.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
