namespace PedidosApp
{
    partial class FrmFactura
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListView lvPedidos;
        private System.Windows.Forms.ColumnHeader chId;
        private System.Windows.Forms.ColumnHeader chFecha;
        private System.Windows.Forms.ColumnHeader chCliente;
        private System.Windows.Forms.Button btnVerPedidos;
        private System.Windows.Forms.Button btnGenerarFactura;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnSalir;
        private Microsoft.Reporting.WinForms.ReportViewer rvFactura;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.lvPedidos = new System.Windows.Forms.ListView();
            this.chId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chFecha = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chCliente = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnVerPedidos = new System.Windows.Forms.Button();
            this.btnGenerarFactura = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.rvFactura = new Microsoft.Reporting.WinForms.ReportViewer();
            this.dsFactura = new PedidosApp.DsFactura();
            this.spRptFacturaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.spRptFacturaTableAdapter = new PedidosApp.DsFacturaTableAdapters.spRptFacturaTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dsFactura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spRptFacturaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // lvPedidos
            // 
            this.lvPedidos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chId,
            this.chFecha,
            this.chCliente});
            this.lvPedidos.FullRowSelect = true;
            this.lvPedidos.GridLines = true;
            this.lvPedidos.HideSelection = false;
            this.lvPedidos.Location = new System.Drawing.Point(12, 12);
            this.lvPedidos.Name = "lvPedidos";
            this.lvPedidos.Size = new System.Drawing.Size(390, 150);
            this.lvPedidos.TabIndex = 0;
            this.lvPedidos.UseCompatibleStateImageBehavior = false;
            this.lvPedidos.View = System.Windows.Forms.View.Details;
            // 
            // chId
            // 
            this.chId.Text = "ID";
            this.chId.Width = 50;
            // 
            // chFecha
            // 
            this.chFecha.Text = "Fecha";
            this.chFecha.Width = 80;
            // 
            // chCliente
            // 
            this.chCliente.Text = "Cliente";
            this.chCliente.Width = 240;
            // 
            // btnVerPedidos
            // 
            this.btnVerPedidos.Location = new System.Drawing.Point(12, 168);
            this.btnVerPedidos.Name = "btnVerPedidos";
            this.btnVerPedidos.Size = new System.Drawing.Size(90, 30);
            this.btnVerPedidos.TabIndex = 3;
            this.btnVerPedidos.Text = "Ver pedidos";
            this.btnVerPedidos.UseVisualStyleBackColor = true;
            this.btnVerPedidos.Click += new System.EventHandler(this.btnVerPedidos_Click);
            // 
            // btnGenerarFactura
            // 
            this.btnGenerarFactura.Location = new System.Drawing.Point(108, 168);
            this.btnGenerarFactura.Name = "btnGenerarFactura";
            this.btnGenerarFactura.Size = new System.Drawing.Size(90, 30);
            this.btnGenerarFactura.TabIndex = 2;
            this.btnGenerarFactura.Text = "Generar factura";
            this.btnGenerarFactura.UseVisualStyleBackColor = true;
            this.btnGenerarFactura.Click += new System.EventHandler(this.btnGenerarFactura_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.Location = new System.Drawing.Point(204, 168);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(90, 30);
            this.btnImprimir.TabIndex = 1;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(300, 168);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(90, 30);
            this.btnSalir.TabIndex = 0;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // rvFactura
            // 
            this.rvFactura.Dock = System.Windows.Forms.DockStyle.Bottom;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.spRptFacturaBindingSource;
            this.rvFactura.LocalReport.DataSources.Add(reportDataSource1);
            this.rvFactura.LocalReport.ReportEmbeddedResource = "PedidosApp.Reportes.Factura.rdlc";
            this.rvFactura.Location = new System.Drawing.Point(0, 204);
            this.rvFactura.Name = "rvFactura";
            this.rvFactura.ServerReport.BearerToken = null;
            this.rvFactura.Size = new System.Drawing.Size(414, 357);
            this.rvFactura.TabIndex = 5;
            // 
            // dsFactura
            // 
            this.dsFactura.DataSetName = "DsFactura";
            this.dsFactura.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // spRptFacturaBindingSource
            // 
            this.spRptFacturaBindingSource.DataMember = "spRptFactura";
            this.spRptFacturaBindingSource.DataSource = this.dsFactura;
            // 
            // spRptFacturaTableAdapter
            // 
            this.spRptFacturaTableAdapter.ClearBeforeFill = true;
            // 
            // FrmFactura
            // 
            this.ClientSize = new System.Drawing.Size(414, 561);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnGenerarFactura);
            this.Controls.Add(this.btnVerPedidos);
            this.Controls.Add(this.lvPedidos);
            this.Controls.Add(this.rvFactura);
            this.Name = "FrmFactura";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Factura - Pedidos";
            ((System.ComponentModel.ISupportInitialize)(this.dsFactura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spRptFacturaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.BindingSource spRptFacturaBindingSource;
        private DsFactura dsFactura;
        private DsFacturaTableAdapters.spRptFacturaTableAdapter spRptFacturaTableAdapter;
    }
}