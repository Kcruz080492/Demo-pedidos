using System.Data;
using System.IO;
using System.Windows.Forms;
using DemoSistema.Negocio;
using Microsoft.Reporting.WinForms;

namespace Demo_Sistema
{
    public partial class FrmConsultaPedidosFechas : Form
    {
        private readonly NPedido negocio = new NPedido();
        private readonly ReportViewer visor = new ReportViewer();

        public FrmConsultaPedidosFechas()
        {
            InitializeComponent();
            visor.Dock = DockStyle.Fill;
            visor.Visible = false;
            pnlReporte.Controls.Add(visor);
        }

        private void btnConsultar_Click(object? sender, EventArgs e)
        {
            pnlReporte.Visible = false;
            visor.Visible = false;

            DateTime fechaInicio = dtpDesde.Value.Date;
            DateTime fechaFin = dtpHasta.Value.Date;
            if (fechaInicio > fechaFin)
            {
                MessageBox.Show(this,
                    "La fecha inicial no puede ser posterior a la fecha final.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable filas = negocio.ListarPorFecha(fechaInicio, fechaFin);
                if (filas.Rows.Count == 0)
                {
                    MessageBox.Show(this,
                        "No hay pedidos en el rango de fechas seleccionado.",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string ruta = Path.Combine(AppContext.BaseDirectory,
                    "Reportes", "RptPedidosPorFecha.rdlc");
                if (!File.Exists(ruta))
                    throw new FileNotFoundException(
                        "No se encontró el RDLC de pedidos por fecha.", ruta);

                visor.Reset();
                visor.ProcessingMode = ProcessingMode.Local;
                visor.LocalReport.ReportPath = ruta;
                visor.LocalReport.DataSources.Add(
                    new ReportDataSource("DsPedidosFechas", filas));
                visor.Visible = true;
                pnlReporte.Visible = true;
                visor.RefreshReport();
            }
            catch (Exception ex)
            {
                visor.Visible = false;
                pnlReporte.Visible = false;
                MessageBox.Show(this,
                    "No se pudo mostrar el reporte de pedidos.\n" + ex.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
