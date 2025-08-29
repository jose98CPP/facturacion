namespace PedidosApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dateTimePickerFromDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerToDate = new System.Windows.Forms.DateTimePicker();
            this.BtnToday = new System.Windows.Forms.Button();
            this.BtnLast7Days = new System.Windows.Forms.Button();
            this.BtnThisMonth = new System.Windows.Forms.Button();
            this.BtnLast30Days = new System.Windows.Forms.Button();
            this.BtnThisYear = new System.Windows.Forms.Button();
            this.BtnApplyCustomDate = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.salesReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salesListingBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.netSalesByPeriodBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.salesReportBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesListingBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.netSalesByPeriodBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePickerFromDate
            // 
            this.dateTimePickerFromDate.Location = new System.Drawing.Point(180, 31);
            this.dateTimePickerFromDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dateTimePickerFromDate.Name = "dateTimePickerFromDate";
            this.dateTimePickerFromDate.Size = new System.Drawing.Size(447, 39);
            this.dateTimePickerFromDate.TabIndex = 0;
            // 
            // dateTimePickerToDate
            // 
            this.dateTimePickerToDate.Location = new System.Drawing.Point(180, 77);
            this.dateTimePickerToDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dateTimePickerToDate.Name = "dateTimePickerToDate";
            this.dateTimePickerToDate.Size = new System.Drawing.Size(447, 39);
            this.dateTimePickerToDate.TabIndex = 1;
            // 
            // BtnToday
            // 
            this.BtnToday.Location = new System.Drawing.Point(788, 47);
            this.BtnToday.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnToday.Name = "BtnToday";
            this.BtnToday.Size = new System.Drawing.Size(168, 53);
            this.BtnToday.TabIndex = 2;
            this.BtnToday.Text = "Hoy";
            this.BtnToday.UseVisualStyleBackColor = true;
            this.BtnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // BtnLast7Days
            // 
            this.BtnLast7Days.Location = new System.Drawing.Point(968, 47);
            this.BtnLast7Days.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnLast7Days.Name = "BtnLast7Days";
            this.BtnLast7Days.Size = new System.Drawing.Size(168, 53);
            this.BtnLast7Days.TabIndex = 3;
            this.BtnLast7Days.Text = "Últimos 7 Días";
            this.BtnLast7Days.UseVisualStyleBackColor = true;
            this.BtnLast7Days.Click += new System.EventHandler(this.btnLast7Days_Click);
            // 
            // BtnThisMonth
            // 
            this.BtnThisMonth.Location = new System.Drawing.Point(1148, 47);
            this.BtnThisMonth.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnThisMonth.Name = "BtnThisMonth";
            this.BtnThisMonth.Size = new System.Drawing.Size(168, 53);
            this.BtnThisMonth.TabIndex = 4;
            this.BtnThisMonth.Text = "Mes Actual";
            this.BtnThisMonth.UseVisualStyleBackColor = true;
            this.BtnThisMonth.Click += new System.EventHandler(this.btnThisMonth_Click);
            // 
            // BtnLast30Days
            // 
            this.BtnLast30Days.Location = new System.Drawing.Point(1328, 47);
            this.BtnLast30Days.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnLast30Days.Name = "BtnLast30Days";
            this.BtnLast30Days.Size = new System.Drawing.Size(168, 53);
            this.BtnLast30Days.TabIndex = 5;
            this.BtnLast30Days.Text = "Últimos 30 Días";
            this.BtnLast30Days.UseVisualStyleBackColor = true;
            this.BtnLast30Days.Click += new System.EventHandler(this.btnLast30Days_Click);
            // 
            // BtnThisYear
            // 
            this.BtnThisYear.Location = new System.Drawing.Point(788, 116);
            this.BtnThisYear.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnThisYear.Name = "BtnThisYear";
            this.BtnThisYear.Size = new System.Drawing.Size(168, 53);
            this.BtnThisYear.TabIndex = 6;
            this.BtnThisYear.Text = "Año Actual";
            this.BtnThisYear.UseVisualStyleBackColor = true;
            this.BtnThisYear.Click += new System.EventHandler(this.btnThisYear_Click);
            // 
            // BtnApplyCustomDate
            // 
            this.BtnApplyCustomDate.Location = new System.Drawing.Point(968, 116);
            this.BtnApplyCustomDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnApplyCustomDate.Name = "BtnApplyCustomDate";
            this.BtnApplyCustomDate.Size = new System.Drawing.Size(150, 53);
            this.BtnApplyCustomDate.TabIndex = 7;
            this.BtnApplyCustomDate.Text = "Aplicar Personalizado";
            this.BtnApplyCustomDate.UseVisualStyleBackColor = true;
            this.BtnApplyCustomDate.Click += new System.EventHandler(this.btnApplyCustomDate_Click);
            // 
            // reportViewer1
            // 
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "PedidosApp.Reportes.SalesReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(13, 179);
            this.reportViewer1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1777, 716);
            this.reportViewer1.TabIndex = 8;
            // 
            // salesReportBindingSource
            // 
            this.salesReportBindingSource.CurrentChanged += new System.EventHandler(this.salesReportBindingSource_CurrentChanged);
            // 
            // salesListingBindingSource
            // 
            this.salesListingBindingSource.CurrentChanged += new System.EventHandler(this.salesListingBindingSource_CurrentChanged);
            // 
            // netSalesByPeriodBindingSource
            // 
            this.netSalesByPeriodBindingSource.CurrentChanged += new System.EventHandler(this.netSalesByPeriodBindingSource_CurrentChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "Fecha Desde:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 77);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "Fecha Hasta:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1803, 909);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.BtnApplyCustomDate);
            this.Controls.Add(this.BtnThisYear);
            this.Controls.Add(this.BtnLast30Days);
            this.Controls.Add(this.BtnThisMonth);
            this.Controls.Add(this.BtnLast7Days);
            this.Controls.Add(this.BtnToday);
            this.Controls.Add(this.dateTimePickerToDate);
            this.Controls.Add(this.dateTimePickerFromDate);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Reporte de Ventas";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.salesReportBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesListingBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.netSalesByPeriodBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePickerFromDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerToDate;
        private System.Windows.Forms.Button BtnToday;
        private System.Windows.Forms.Button BtnLast7Days;
        private System.Windows.Forms.Button BtnThisMonth;
        private System.Windows.Forms.Button BtnLast30Days;
        private System.Windows.Forms.Button BtnThisYear;
        private System.Windows.Forms.Button BtnApplyCustomDate;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource salesReportBindingSource;
        private System.Windows.Forms.BindingSource salesListingBindingSource;
        private System.Windows.Forms.BindingSource netSalesByPeriodBindingSource;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}