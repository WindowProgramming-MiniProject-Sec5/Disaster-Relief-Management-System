using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace form1
{
    public partial class ReportsForm : Form
    {
        DataTable reportTable = new DataTable();

        public ReportsForm()
        {
            InitializeComponent();

            // Create report table columns
            reportTable.Columns.Add("Report Type");
            reportTable.Columns.Add("Start Date");
            reportTable.Columns.Add("End Date");
            reportTable.Columns.Add("Disaster Type");
            reportTable.Columns.Add("Generated On");

            // Connect table to DataGridView
            dvgReports.DataSource = reportTable;

            dvgReports.ReadOnly = true;
            dvgReports.AllowUserToAddRows = false;
            dvgReports.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dvgReports.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Add report types
            cmbReportType.Items.Add("Disaster Reports");
            cmbReportType.Items.Add("Victim Reports");
            cmbReportType.Items.Add("Relief Request Reports");
            cmbReportType.Items.Add("Resource Reports");
            cmbReportType.Items.Add("Response Team Reports");

            // Connect buttons
            btnGenerateReport.Click += btnGenerateReport_Click;
            btnCleanREport.Click += btnCleanREport_Click;
            btnExportReport.Click += btnExportReport_Click;
        }

        // Generate Report
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a report type.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show("End date cannot be earlier than start date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string disasterType = txtDisasterType.Text.Trim();

            reportTable.Rows.Add(
                cmbReportType.Text,
                dtpStartDate.Value.ToShortDateString(),
                dtpEndDate.Value.ToShortDateString(),
                disasterType == "" ? "All" : disasterType,
                DateTime.Now.ToString("g")
            );

            MessageBox.Show("Report generated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Clear Report
        private void btnCleanREport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;

            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            txtDisasterType.Clear();

            reportTable.Clear();

            MessageBox.Show("Report filters and results cleared.",
                "Cleared",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Export Report
        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (reportTable.Rows.Count == 0)
            {
                MessageBox.Show("There is no report to export.",
                    "No Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog();

            saveFile.Filter = "CSV Files (*.csv)|*.csv";
            saveFile.FileName = "DRMS_Report.csv";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                StringBuilder csv = new StringBuilder();

                // Add column headings
                for (int i = 0; i < reportTable.Columns.Count; i++)
                {
                    csv.Append("\"" +
                        reportTable.Columns[i].ColumnName + "\"");

                    if (i < reportTable.Columns.Count - 1)
                        csv.Append(",");
                }

                csv.AppendLine();

                // Add report records
                foreach (DataRow row in reportTable.Rows)
                {
                    for (int i = 0; i < reportTable.Columns.Count; i++)
                    {
                        string value = row[i].ToString();

                        value = value.Replace("\"", "\"\"");

                        csv.Append("\"" + value + "\"");

                        if (i < reportTable.Columns.Count - 1)
                            csv.Append(",");
                    }

                    csv.AppendLine();
                }

                File.WriteAllText(
                    saveFile.FileName,
                    csv.ToString(),
                    Encoding.UTF8
                );

                MessageBox.Show("Report exported successfully!",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Form Load Event
        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;
        }
    }
}