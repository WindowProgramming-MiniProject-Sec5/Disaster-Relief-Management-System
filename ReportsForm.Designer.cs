namespace form1
{
    partial class ReportsForm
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
            this.lblReportsHeading = new System.Windows.Forms.Label();
            this.lblReportFilters = new System.Windows.Forms.Label();
            this.lblReportType = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblDisasterType = new System.Windows.Forms.Label();
            this.txtDisasterType = new System.Windows.Forms.TextBox();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.btnCleanREport = new System.Windows.Forms.Button();
            this.btnExportReport = new System.Windows.Forms.Button();
            this.lblReportREsults = new System.Windows.Forms.Label();
            this.dvgReports = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dvgReports)).BeginInit();
            this.SuspendLayout();
            // 
            // lblReportsHeading
            // 
            this.lblReportsHeading.AutoSize = true;
            this.lblReportsHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportsHeading.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblReportsHeading.Location = new System.Drawing.Point(400, 25);
            this.lblReportsHeading.Name = "lblReportsHeading";
            this.lblReportsHeading.Size = new System.Drawing.Size(384, 48);
            this.lblReportsHeading.TabIndex = 0;
            this.lblReportsHeading.Text = "Reports Management";
            // 
            // lblReportFilters
            // 
            this.lblReportFilters.AutoSize = true;
            this.lblReportFilters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportFilters.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblReportFilters.Location = new System.Drawing.Point(50, 85);
            this.lblReportFilters.Name = "lblReportFilters";
            this.lblReportFilters.Size = new System.Drawing.Size(168, 32);
            this.lblReportFilters.TabIndex = 1;
            this.lblReportFilters.Text = "Report Filters";
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportType.Location = new System.Drawing.Point(28, 132);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(126, 28);
            this.lblReportType.TabIndex = 2;
            this.lblReportType.Text = "Report Type: ";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Location = new System.Drawing.Point(169, 129);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(250, 36);
            this.cmbReportType.TabIndex = 3;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(169, 191);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(250, 34);
            this.dtpStartDate.TabIndex = 4;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.Location = new System.Drawing.Point(28, 197);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(103, 28);
            this.lblStartDate.TabIndex = 5;
            this.lblStartDate.Text = "Start Date:";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.Location = new System.Drawing.Point(28, 255);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(95, 28);
            this.lblEndDate.TabIndex = 6;
            this.lblEndDate.Text = "End Date:";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(169, 255);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(250, 34);
            this.dtpEndDate.TabIndex = 7;
            // 
            // lblDisasterType
            // 
            this.lblDisasterType.AutoSize = true;
            this.lblDisasterType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisasterType.Location = new System.Drawing.Point(28, 310);
            this.lblDisasterType.Name = "lblDisasterType";
            this.lblDisasterType.Size = new System.Drawing.Size(131, 28);
            this.lblDisasterType.TabIndex = 8;
            this.lblDisasterType.Text = "Disaster Type:";
            // 
            // txtDisasterType
            // 
            this.txtDisasterType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDisasterType.Location = new System.Drawing.Point(169, 312);
            this.txtDisasterType.Name = "txtDisasterType";
            this.txtDisasterType.Size = new System.Drawing.Size(250, 34);
            this.txtDisasterType.TabIndex = 9;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.BackColor = System.Drawing.Color.AntiqueWhite;
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateReport.Location = new System.Drawing.Point(77, 361);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(130, 53);
            this.btnGenerateReport.TabIndex = 10;
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // btnCleanREport
            // 
            this.btnCleanREport.BackColor = System.Drawing.Color.AntiqueWhite;
            this.btnCleanREport.Font = new System.Drawing.Font("Segoe UI", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCleanREport.Location = new System.Drawing.Point(289, 361);
            this.btnCleanREport.Name = "btnCleanREport";
            this.btnCleanREport.Size = new System.Drawing.Size(130, 53);
            this.btnCleanREport.TabIndex = 11;
            this.btnCleanREport.Text = "Clean Report";
            this.btnCleanREport.UseVisualStyleBackColor = false;
            this.btnCleanREport.Click += new System.EventHandler(this.btnCleanREport_Click);
            // 
            // btnExportReport
            // 
            this.btnExportReport.BackColor = System.Drawing.Color.AntiqueWhite;
            this.btnExportReport.Font = new System.Drawing.Font("Segoe UI", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportReport.Location = new System.Drawing.Point(511, 361);
            this.btnExportReport.Name = "btnExportReport";
            this.btnExportReport.Size = new System.Drawing.Size(130, 53);
            this.btnExportReport.TabIndex = 12;
            this.btnExportReport.Text = "Export Report";
            this.btnExportReport.UseVisualStyleBackColor = false;
            this.btnExportReport.Click += new System.EventHandler(this.btnExportReport_Click);
            // 
            // lblReportREsults
            // 
            this.lblReportREsults.AutoSize = true;
            this.lblReportREsults.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportREsults.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblReportREsults.Location = new System.Drawing.Point(28, 426);
            this.lblReportREsults.Name = "lblReportREsults";
            this.lblReportREsults.Size = new System.Drawing.Size(151, 28);
            this.lblReportREsults.TabIndex = 13;
            this.lblReportREsults.Text = "Report Results";
            // 
            // dvgReports
            // 
            this.dvgReports.AllowUserToAddRows = false;
            this.dvgReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgReports.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dvgReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgReports.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dvgReports.GridColor = System.Drawing.Color.DimGray;
            this.dvgReports.Location = new System.Drawing.Point(33, 457);
            this.dvgReports.MultiSelect = false;
            this.dvgReports.Name = "dvgReports";
            this.dvgReports.ReadOnly = true;
            this.dvgReports.RowHeadersWidth = 62;
            this.dvgReports.RowTemplate.Height = 28;
            this.dvgReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgReports.Size = new System.Drawing.Size(1056, 225);
            this.dvgReports.TabIndex = 14;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.dvgReports);
            this.Controls.Add(this.lblReportREsults);
            this.Controls.Add(this.btnExportReport);
            this.Controls.Add(this.btnCleanREport);
            this.Controls.Add(this.btnGenerateReport);
            this.Controls.Add(this.txtDisasterType);
            this.Controls.Add(this.lblDisasterType);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.cmbReportType);
            this.Controls.Add(this.lblReportType);
            this.Controls.Add(this.lblReportFilters);
            this.Controls.Add(this.lblReportsHeading);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DRMS Report";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblReportsHeading;
        private System.Windows.Forms.Label lblReportFilters;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblDisasterType;
        private System.Windows.Forms.TextBox txtDisasterType;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnCleanREport;
        private System.Windows.Forms.Button btnExportReport;
        private System.Windows.Forms.Label lblReportREsults;
        private System.Windows.Forms.DataGridView dvgReports;
    }
}