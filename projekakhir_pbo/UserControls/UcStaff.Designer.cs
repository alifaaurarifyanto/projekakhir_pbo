namespace projekakhir_pbo.UserControls
{
    partial class UcStaff
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnPetani;
        private System.Windows.Forms.Button btnLahan;
        private System.Windows.Forms.Button btnPanen;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebar = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.btnPetani = new System.Windows.Forms.Button();
            this.btnLahan = new System.Windows.Forms.Button();
            this.btnPanen = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();

            // sidebar
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Width = 150;
            this.sidebar.BackColor = System.Drawing.Color.ForestGreen;

            // btnPetani
            this.btnPetani.Text = "Data Petani";
            this.btnPetani.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPetani.Height = 40;
            this.btnPetani.Click += new System.EventHandler(this.btnPetani_Click);

            // btnLahan
            this.btnLahan.Text = "Data Lahan";
            this.btnLahan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLahan.Height = 40;
            this.btnLahan.Click += new System.EventHandler(this.btnLahan_Click);

            // btnPanen
            this.btnPanen.Text = "Data Panen";
            this.btnPanen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPanen.Height = 40;
            this.btnPanen.Click += new System.EventHandler(this.btnPanen_Click);

            // btnLogout
            this.btnLogout.Text = "Logout";
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.Height = 40;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // lblWelcome
            this.lblWelcome.Text = "Selamat Datang, Staff AgroHarvest";
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Height = 50;
            this.lblWelcome.BackColor = System.Drawing.Color.White;

            // lblTitle
            this.lblTitle.Text = "";
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Height = 40;
            this.lblTitle.BackColor = System.Drawing.Color.White;

            // add buttons to sidebar
            this.sidebar.Controls.Add(this.btnPanen);
            this.sidebar.Controls.Add(this.btnLahan);
            this.sidebar.Controls.Add(this.btnPetani);
            this.sidebar.Controls.Add(this.btnLogout);

            // panelContent
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.BackColor = System.Drawing.Color.White;

            // UcStaff
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.sidebar);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
        }
    }
}
