using Microsoft.Reporting.WinForms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CapaDatos;

namespace PedidosApp
{
    public partial class FrmFactura : Form
    {
        public FrmFactura()
        {
            InitializeComponent();
        }

        // ---- Eventos ----
        private void FrmFactura_Load(object sender, EventArgs e)
        {
            CargarPedidos();
        }

        private void btnVerPedidos_Click(object sender, EventArgs e)
        {
            CargarPedidos();
        }

        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
            if (lvPedidos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un pedido primero.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int orderId = Convert.ToInt32(lvPedidos.SelectedItems[0].Text);
            CargarReporte(orderId);
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            rvFactura.PrintDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ---- Métodos auxiliares ----
        private void CargarPedidos()
        {
            try
            {
                lvPedidos.Items.Clear();
                using (SqlConnection cn = new SqlConnection("Data Source=hp\\SQLEPXPRESS;Initial Catalog=Bike_Store;Integrated Security=True;Encrypt=False"))
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        @"SELECT o.order_id,
                                 o.order_date,
                                 c.first_name + ' ' + c.last_name AS cliente
                          FROM orders o
                          JOIN customers c ON c.customer_id = o.customer_id
                          ORDER BY o.order_id DESC", cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow r in dt.Rows)
                    {
                        var lvi = new ListViewItem(r["order_id"].ToString());
                        lvi.SubItems.Add(((DateTime)r["order_date"]).ToString("dd/MM/yyyy"));
                        lvi.SubItems.Add(r["cliente"].ToString());
                        lvPedidos.Items.Add(lvi);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pedidos:\n" + ex.Message, "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarReporte(int orderId)
        {
            try
            {
                DFactura dal = new DFactura();
                DataTable dtDetalle = dal.GetFacturaDetalle(orderId);
                DataTable dtTotales = dal.GetFacturaTotales(orderId);

                rvFactura.LocalReport.DataSources.Clear();
                rvFactura.LocalReport.DataSources.Add(new ReportDataSource("FacturaDetalle", dtDetalle));
                rvFactura.LocalReport.DataSources.Add(new ReportDataSource("FacturaTotales", dtTotales));
                rvFactura.LocalReport.ReportEmbeddedResource = "PedidosApp.Reportes.Factura.rdlc";

                rvFactura.SetDisplayMode(DisplayMode.PrintLayout);
                rvFactura.ZoomMode = ZoomMode.Percent;
                rvFactura.ZoomPercent = 100;
                rvFactura.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar la factura:\n" + ex.Message, "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}