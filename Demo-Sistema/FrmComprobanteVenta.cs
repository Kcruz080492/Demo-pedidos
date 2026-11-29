using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using DemoSistema.Negocio;
using Microsoft.Reporting.WinForms;

namespace Demo_Sistema
{
    public partial class FrmComprobanteVenta : Form
    {
        private readonly NComprobanteVenta negocio = new NComprobanteVenta();
        private readonly ReportViewer visor = new ReportViewer();
        public FrmComprobanteVenta()
        {
            InitializeComponent();
            visor.Dock = DockStyle.Fill;
            visor.Visible = false;
            Controls.Add(visor);
            visor.BringToFront();
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            visor.Visible = false;
            try
            {
                int id = decimal.ToInt32(nudIdVenta.Value);
                DataTable filas = negocio.Obtener(id);
                if (filas.Rows.Count == 0)
                {
                    MessageBox.Show(this, "No se encontró un pedido con detalle.",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string ruta = Path.Combine(AppContext.BaseDirectory,
                    "Reportes", "RptComprobanteVenta.rdlc");
                if (!File.Exists(ruta))
                    throw new FileNotFoundException("No se encontró el RDLC.", ruta);
                visor.Reset();
                visor.ProcessingMode = ProcessingMode.Local;
                visor.LocalReport.ReportPath = ruta;
                visor.LocalReport.DataSources.Add(
                    new ReportDataSource("DsComprobanteVenta", filas));
                visor.Visible = true;
                visor.RefreshReport();
            }
            catch (Exception ex)
            {
                visor.Visible = false;
                MessageBox.Show(this, "No se pudo mostrar el comprobante.\n"
                    + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
