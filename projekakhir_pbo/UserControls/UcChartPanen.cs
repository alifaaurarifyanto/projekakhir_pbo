using Npgsql;
using projekakhir_pbo.Repositories;
using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace projekakhir_pbo.UserControls
{
    public partial class UcChartPanen : UserControl
    {
        public UcChartPanen()
        {
            InitializeComponent();
            this.Load += UcChartPanen_Load;
            this.BackColor = System.Drawing.Color.ForestGreen;
        }

        private void UcChartPanen_Load(object sender, EventArgs e)
        {
            LoadChartPanen();
        }

        private void LoadChartPanen()
        {
            var repo = new PanenRepository(Database.ConnString);
            var data = repo.GetChartData();

            chartPanen.Series.Clear();
            chartPanen.ChartAreas[0].AxisX.Title = "Tanaman";
            chartPanen.ChartAreas[0].AxisY.Title = "Total Hasil Panen (kg)";

            Series series = new Series("Panen");
            series.ChartType = SeriesChartType.Column;

            foreach (var item in data)
            {
                series.Points.AddXY(item.NamaTanaman, item.TotalPanen);
            }

            chartPanen.Series.Add(series);
        }
    }
}
