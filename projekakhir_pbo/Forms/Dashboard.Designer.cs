namespace projekakhir_pbo
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelSidebar;
        private Panel panelContent;
        private Button btnPetani;
        private Button btnLahan;
        private Button btnPanen;

        private void InitializeComponent()
        {
            this.panelSidebar = new Panel();
            this.panelContent = new Panel();
            this.btnPetani = new Button();
            this.btnLahan = new Button();
            this.btnPanen = new Button();

            // panelSidebar
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Width = 200;
            this.panelSidebar.BackColor = System.Drawing.Color.DarkGreen;

            // btnPetani
            this.btnPetani.Text = "Petani";
            this.btnPetani.Dock = DockStyle.Top;
            this.btnPetani.Height = 50;
            this.btnPetani.Click += new EventHandler(this.btnPetani_Click);

            // btnLahan
            this.btnLahan.Text = "Lahan";
            this.btnLahan.Dock = DockStyle.Top;
            this.btnLahan.Height = 50;
            this.btnLahan.Click += new EventHandler(this.btnLahan_Click);

            // btnPanen
            this.btnPanen.Text = "Panen";
            this.btnPanen.Dock = DockStyle.Top;
            this.btnPanen.Height = 50;
            this.btnPanen.Click += new EventHandler(this.btnPanen_Click);

            // add buttons ke sidebar
            this.panelSidebar.Controls.Add(this.btnPanen);
            this.panelSidebar.Controls.Add(this.btnLahan);
            this.panelSidebar.Controls.Add(this.btnPetani);

            // panelContent
            this.panelContent.Dock = DockStyle.Fill;
            this.panelContent.BackColor = System.Drawing.Color.White;

            // Form Dashboard
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.Text = "Dashboard";
        }
    }
}
