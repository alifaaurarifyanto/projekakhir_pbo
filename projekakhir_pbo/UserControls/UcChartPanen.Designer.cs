using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace projekakhir_pbo.UserControls
{
    partial class UcChartPanen
    {
        private Chart chartPanen;
        private Label lblTitle;

        private void InitializeComponent()
        {
            this.chartPanen = new Chart();
            this.lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartPanen)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Dock = DockStyle.Top;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Text = "Grafik Panen";
            this.lblTitle.Size = new Size(800, 40);

            // chartPanen
            this.chartPanen.Dock = DockStyle.Fill;
            this.chartPanen.ChartAreas.Add(new ChartArea("ChartArea1"));

            // UcChartPanen
            this.Controls.Add(this.chartPanen);
            this.Controls.Add(this.lblTitle);
            this.Name = "UcChartPanen";
            this.Size = new Size(800, 500);

            ((System.ComponentModel.ISupportInitialize)(this.chartPanen)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
