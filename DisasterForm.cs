using System;
using System.Data;
using System.Windows.Forms;

namespace form1
{
    public partial class DisasterForm : Form
    {
        DataTable disasterTable = new DataTable();

        public DisasterForm()
        {
            InitializeComponent();

            disasterTable.Columns.Add("Disaster Name");
            disasterTable.Columns.Add("Disaster Type");
            disasterTable.Columns.Add("Location");
            disasterTable.Columns.Add("Disaster Date");
            disasterTable.Columns.Add("Severity");
            disasterTable.Columns.Add("Description");

            dgvDisasters.DataSource = disasterTable;
            dgvDisasters.AllowUserToAddRows = false;
            dgvDisasters.CellClick += dgvDisasters_CellClick;
        }

        // ADD DISASTER
        private void btnAddDisaster_Click(object sender, EventArgs e)
        {
            if (txtDisasterName.Text.Trim() == "" ||
                txtDisasterType.Text.Trim() == "" ||
                txtLocation.Text.Trim() == "" ||
                txtDisasterDate.Text.Trim() == "" ||
                txtSEverity.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            disasterTable.Rows.Add(
                txtDisasterName.Text,
                txtDisasterType.Text,
                txtLocation.Text,
                txtDisasterDate.Text,
                txtSEverity.Text,
                txtDescription.Text
            );

            MessageBox.Show("Disaster added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearFields();
        }

        // UPDATE DISASTER
        private void btnUpdateDisaster_Click(object sender, EventArgs e)
        {
            if (dgvDisasters.CurrentRow == null)
            {
                MessageBox.Show("Please select a disaster first.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this disaster?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DataRow row = ((DataRowView)dgvDisasters.CurrentRow.DataBoundItem).Row;

                row["Disaster Name"] = txtDisasterName.Text;
                row["Disaster Type"] = txtDisasterType.Text;
                row["Location"] = txtLocation.Text;
                row["Disaster Date"] = txtDisasterDate.Text;
                row["Severity"] = txtSEverity.Text;
                row["Description"] = txtDescription.Text;

                MessageBox.Show("Disaster updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
            }
        }

        // DELETE DISASTER
        private void btnDeleteDisaster_Click(object sender, EventArgs e)
        {
            if (dgvDisasters.CurrentRow == null)
            {
                MessageBox.Show("Please select a disaster first.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this disaster?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DataRow row = ((DataRowView)dgvDisasters.CurrentRow.DataBoundItem).Row;
                disasterTable.Rows.Remove(row);
                MessageBox.Show("Disaster deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
            }
        }

        // CLEAR FIELDS
        private void btnClearDisaster_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtDisasterName.Clear();
            txtDisasterType.Clear();
            txtLocation.Clear();
            txtDisasterDate.Clear();
            txtSEverity.Clear();
            txtDescription.Clear();

            dgvDisasters.ClearSelection();
        }

        // SEARCH DISASTER
        private void btnSearchDisaster_Click(object sender, EventArgs e)
        {
            string search = txtSearchDisaster.Text.Trim();

            if (search == "")
            {
                disasterTable.DefaultView.RowFilter = "";
            }
            else
            {
                string safeSearch = search.Replace("'", "''");

                disasterTable.DefaultView.RowFilter =
                    "[Disaster Name] LIKE '%" + safeSearch + "%'";
            }
        }

        // SELECT A DISASTER FROM THE TABLE
        private void dgvDisasters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDisasters.Rows[e.RowIndex];

                txtDisasterName.Text = Convert.ToString(row.Cells[0].Value);
                txtDisasterType.Text = Convert.ToString(row.Cells[1].Value);
                txtLocation.Text = Convert.ToString(row.Cells[2].Value);
                txtDisasterDate.Text = Convert.ToString(row.Cells[3].Value);
                txtSEverity.Text = Convert.ToString(row.Cells[4].Value);
                txtDescription.Text = Convert.ToString(row.Cells[5].Value);
            }
        }
        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void lblSeverity_Click(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnAddDisaster_Click(sender, e);
        }

        private void DisasterForm_Load(object sender, EventArgs e)
        {
        }
    }
}