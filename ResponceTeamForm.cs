using System;
using System.Data;
using System.Windows.Forms;

namespace form1
{
    public partial class ResponceTeamForm : Form
    {
        DataTable responseTable = new DataTable();

        public ResponceTeamForm()
        {
            InitializeComponent();

            // Create table columns
            responseTable.Columns.Add("Team Name");
            responseTable.Columns.Add("Team Leader");
            responseTable.Columns.Add("Specialization");
            responseTable.Columns.Add("Contact Number");
            responseTable.Columns.Add("Team Location");
            responseTable.Columns.Add("Availability Status");

            // Connect table to DataGridView
            dgvResponse.DataSource = responseTable;

            dgvResponse.AllowUserToAddRows = false;
            dgvResponse.ReadOnly = true;
            dgvResponse.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResponse.MultiSelect = false;
            dgvResponse.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Availability options
            cmbTeamStatus.Items.Clear();
            cmbTeamStatus.Items.Add("Available");
            cmbTeamStatus.Items.Add("Deployed");
            cmbTeamStatus.Items.Add("Unavailable");

            // Connect buttons
            btnAddResponse.Click += btnAddResponse_Click;
            btnUpdateResponse.Click += btnUpdateResponse_Click;
            btnDeleteResponse.Click += btnDeleteResponse_Click;
            btnClearResponse.Click += btnClearResponse_Click;
            btnSearchResponse.Click += btnSearchResponse_Click;

            // Connect DataGridView
            dgvResponse.CellClick += dgvResponse_CellClick;
        }

        private void btnAddResponse_Click(object sender, EventArgs e)
        {
            if (txtTeamName.Text.Trim() == "" ||
                txtTeamLeader.Text.Trim() == "" ||
                txtSpecialization.Text.Trim() == "" ||
                txtResourceLocation.Text.Trim() == "" ||
                txtTeamLocation.Text.Trim() == "" ||
                cmbTeamStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            responseTable.Rows.Add(
                txtTeamName.Text,
                txtTeamLeader.Text,
                txtSpecialization.Text,
                txtResourceLocation.Text,
                txtTeamLocation.Text,
                cmbTeamStatus.Text
            );

            MessageBox.Show("Response team registered successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearFields();
        }

        private void btnUpdateResponse_Click(object sender, EventArgs e)
        {
            if (dgvResponse.CurrentRow == null ||
                dgvResponse.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a team to update.");
                return;
            }

            if (txtTeamName.Text.Trim() == "" ||
                txtTeamLeader.Text.Trim() == "" ||
                txtSpecialization.Text.Trim() == "" ||
                txtResourceLocation.Text.Trim() == "" ||
                txtTeamLocation.Text.Trim() == "" ||
                cmbTeamStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this response team?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int index = dgvResponse.CurrentRow.Index;

                responseTable.Rows[index]["Team Name"] = txtTeamName.Text;
                responseTable.Rows[index]["Team Leader"] = txtTeamLeader.Text;
                responseTable.Rows[index]["Specialization"] = txtSpecialization.Text;
                responseTable.Rows[index]["Contact Number"] = txtResourceLocation.Text;
                responseTable.Rows[index]["Team Location"] = txtTeamLocation.Text;
                responseTable.Rows[index]["Availability Status"] = cmbTeamStatus.Text;

                MessageBox.Show("Response team updated successfully!");

                ClearFields();
            }
        }

        private void btnDeleteResponse_Click(object sender, EventArgs e)
        {
            if (dgvResponse.CurrentRow == null ||
                dgvResponse.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a team to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this response team?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int index = dgvResponse.CurrentRow.Index;
                responseTable.Rows.RemoveAt(index);

                MessageBox.Show("Response team deleted successfully!");

                ClearFields();
            }
        }

        private void btnClearResponse_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSearchResponse_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchResponse.Text.Trim();

            if (searchText == "")
            {
                responseTable.DefaultView.RowFilter = "";
            }
            else
            {
                string safeText = searchText.Replace("'", "''");

                responseTable.DefaultView.RowFilter =
                    "[Team Name] LIKE '%" + safeText + "%'";
            }
        }

        private void dgvResponse_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvResponse.Rows[e.RowIndex];

                txtTeamName.Text = row.Cells["Team Name"].Value.ToString();
                txtTeamLeader.Text = row.Cells["Team Leader"].Value.ToString();
                txtSpecialization.Text = row.Cells["Specialization"].Value.ToString();
                txtResourceLocation.Text = row.Cells["Contact Number"].Value.ToString();
                txtTeamLocation.Text = row.Cells["Team Location"].Value.ToString();
                cmbTeamStatus.Text = row.Cells["Availability Status"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtTeamName.Clear();
            txtTeamLeader.Clear();
            txtSpecialization.Clear();
            txtResourceLocation.Clear();
            txtTeamLocation.Clear();
            cmbTeamStatus.SelectedIndex = -1;
            txtSearchResponse.Clear();

            responseTable.DefaultView.RowFilter = "";

            dgvResponse.ClearSelection();
        }

        private void ResponceTeamForm_Load(object sender, EventArgs e)
        {
            // Form load event
        }
        private void lblResponseHeading_Click(object sender, EventArgs e)
        {
            // Heading label click event
        }

        private void btnDeleteResponse_Click_1(object sender, EventArgs e)
        {

        }
    }
}