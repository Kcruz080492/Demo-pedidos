using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using DemoSistema.Negocio;
using Microsoft.Reporting.WinForms;

namespace Demo_Sistema
{
    public partial class FrmReporteProductos : Form
    {
        private readonly NProducto negocioProducto = new NProducto();
        private readonly ReportViewer reportViewer;
        public FrmReporteProductos()
        {

        InitializeComponent();
            
            reportViewer = new ReportViewer

            {
                Name = "rvProductos",
                Dock = DockStyle.Fill,
                ProcessingMode = ProcessingMode.Local
            };

            Controls.Add(reportViewer);
            Load += FrmReporteProductos_Load;
        }

        private void FrmReporteProductos_Load(object? sender, EventArgs e)
        {
            try
            {
                string rutaReporte = Path.Combine(
                    AppContext.BaseDirectory, "Reportes", "RptProductos.rdlc");

                if (!File.Exists(rutaReporte))
                {
                    throw new FileNotFoundException(
                        $"No se encontró el archivo RDLC.\n{rutaReporte}",
                        rutaReporte);
                }

                DataTable productos = negocioProducto.Listar();
                var origen = new ReportDataSource("DsProductos", productos);

                reportViewer.LocalReport.ReportPath = rutaReporte;
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(origen);
                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"No se pudo cargar el reporte.\n{ex.Message}",
                    "Reporte de productos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
