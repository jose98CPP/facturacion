using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;
using Xceed.Words.NET;
using CapaNegocio;

namespace PedidosApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicializar el ReportViewer
            this.reportViewer1.RefreshReport();

            // Generar un reporte por defecto al cargar (usando la fecha fija 2019-11-03)
            GetSalesReport(new DateTime(2019, 11, 3), new DateTime(2019, 11, 3, 23, 59, 59));
        }

        private void GetSalesReport(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Crear el modelo de reporte
                SalesReport reportModel = new SalesReport();
                reportModel.createSalesOrderReport(startDate, endDate);

                // Verificar si hay datos
                if (reportModel.salesListing == null || reportModel.salesListing.Count == 0)
                {
                    MessageBox.Show($"No se encontraron datos para el rango: {startDate:yyyy-MM-dd} a {endDate:yyyy-MM-dd}.");
                    return;
                }

                // Configurar el ReportViewer
                reportViewer1.ProcessingMode = ProcessingMode.Local;
                // No es necesario establecer ReportPath ya que está configurado en el diseñador como ReportEmbeddedResource
                reportViewer1.LocalReport.DataSources.Clear();

                // Enlazar los DataSources al ReportViewer
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("salesReport", new List<SalesReport> { reportModel }));
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("salesListing", reportModel.salesListing));
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("netSalesByPeriod", reportModel.netSalesByPeriod));

                // Enlazar datos a los BindingSources (opcional, para el diseñador)
                salesReportBindingSource.DataSource = reportModel;
                salesListingBindingSource.DataSource = reportModel.salesListing;
                netSalesByPeriodBindingSource.DataSource = reportModel.netSalesByPeriod;

                // Refrescar el reporte
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            var fromDate = new DateTime(2019, 11, 3);
            var toDate = new DateTime(2019, 11, 3, 23, 59, 59);
            GetSalesReport(fromDate, toDate);
        }

        private void btnLast7Days_Click(object sender, EventArgs e)
        {
            var fromDate = new DateTime(2019, 11, 3).AddDays(-7);
            var toDate = new DateTime(2019, 11, 3, 23, 59, 59);
            GetSalesReport(fromDate, toDate);
        }

        private void btnThisMonth_Click(object sender, EventArgs e)
        {
            var fromDate = new DateTime(2019, 11, 1);
            var toDate = new DateTime(2019, 11, 3, 23, 59, 59);
            GetSalesReport(fromDate, toDate);
        }

        private void btnLast30Days_Click(object sender, EventArgs e)
        {
            var fromDate = new DateTime(2019, 11, 3).AddDays(-30);
            var toDate = new DateTime(2019, 11, 3, 23, 59, 59);
            GetSalesReport(fromDate, toDate);
        }

        private void btnThisYear_Click(object sender, EventArgs e)
        {
            var fromDate = new DateTime(2019, 1, 1);
            var toDate = new DateTime(2019, 11, 3, 23, 59, 59);
            GetSalesReport(fromDate, toDate);
        }

        private void btnApplyCustomDate_Click(object sender, EventArgs e)
        {
            var fromDate = dateTimePickerFromDate.Value;
            var toDate = dateTimePickerToDate.Value;
            GetSalesReport(fromDate, new DateTime(toDate.Year, toDate.Month, toDate.Day, 23, 59, 59));
        }

        private void salesReportBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            // Opcional: Manejar cambios en los datos si es necesario
        }

        private void salesListingBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            // Opcional: Manejar cambios en los datos si es necesario
        }

        private void netSalesByPeriodBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            // Opcional: Manejar cambios en los datos si es necesario
        }
    }
}