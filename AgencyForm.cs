using System;
using System.Data;
using System.Windows.Forms;

namespace form1
{
    public partial class AgencyForm : Form
    {
        private DataTable agencyTable;

        public AgencyForm()
        {
            InitializeComponent();

            // Create the agency table
            agencyTable = new DataTable();

            agencyTable.Columns.Add("Agency Name");
            agencyTable.Columns.Add("Representative Name");
            agencyTable.Columns.Add("Phone Number");
            agencyTable.Columns.Add("Address");
            agencyTable.Columns.Add("Email Address");
            agencyTable.Columns.Add("Area of Operation");

            // Connect table to DataGridView
            dgvAgencies.DataSource = agencyTable;

            // Configure DataGridView
            dgvAgencies.AllowUserToAddRows = false;
            dgvAgencies.ReadOnly = true;
            dgvAgencies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAgencies.MultiSelect = false;

            // Connect button events
            btnAddAgency.Click += btnAddAgency_Click;
            btnUpdateAgency.Click += btnUpdateAgency_Click;
            btnDeleteAgency.Click += btnDeleteAgency_Click;
            btnClearAgency.Click += btnClearAgency_Click;
            btnSearchAgency.Click += btnSearchAgency_Click;

            // Connect table selection event
            dgvAgencies.CellClick += dgvAgencies_CellClick;
        }

        // ADD AGENCY
        private void btnAddAgency_Click(object sender, EventArgs e)
        {
            if (txtAgencyName.Text.Trim() == "" ||
                txtRepresentativePerson.Text.Trim() == "" ||
                txtPhoneNUmber.Text.Trim() == "" ||
                txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            agencyTable.Rows.Add(
                txtAgencyName.Text,
                txtRepresentativePerson.Text,
                txtPhoneNUmber.Text,
                txtAddress.Text,
                txtEmailAddress.Text,
                txtAreaOperation.Text
            );

            MessageBox.Show("Agency added successfully!");

            ClearFields();
        }

        // UPDATE AGENCY
        private void btnUpdateAgency_Click(object sender, EventArgs e)
        {
            if (dgvAgencies.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an agency to update.");
                return;
            }

            if (txtAgencyName.Text.Trim() == "" ||
                txtRepresentativePerson.Text.Trim() == "" ||
                txtPhoneNUmber.Text.Trim() == "" ||
                txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this agency?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DataRowView selectedRow =
                    dgvAgencies.SelectedRows[0].DataBoundItem as DataRowView;

                if (selectedRow != null)
                {
                    selectedRow["Agency Name"] = txtAgencyName.Text;
                    selectedRow["Representative Name"] = txtRepresentativePerson.Text;
                    selectedRow["Phone Number"] = txtPhoneNUmber.Text;
                    selectedRow["Address"] = txtAddress.Text;
                    selectedRow["Email Address"] = txtEmailAddress.Text;
                    selectedRow["Area of Operation"] = txtAreaOperation.Text;

                    MessageBox.Show("Agency updated successfully!");

                    ClearFields();
                }
            }
        }

        // DELETE AGENCY
        private void btnDeleteAgency_Click(object sender, EventArgs e)
        {
            if (dgvAgencies.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an agency to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this agency?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                DataRowView selectedRow =
                    dgvAgencies.SelectedRows[0].DataBoundItem as DataRowView;

                if (selectedRow != null)
                {
                    selectedRow.Row.Delete();

                    MessageBox.Show("Agency deleted successfully!");

                    ClearFields();
                }
            }
        }

        // CLEAR FIELDS
        private void btnClearAgency_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAgencyName.Clear();
            txtRepresentativePerson.Clear();
            txtPhoneNUmber.Clear();
            txtAddress.Clear();
            txtEmailAddress.Clear();
            txtAreaOperation.Clear();

            dgvAgencies.ClearSelection();
        }

        // SEARCH AGENCY
        private void btnSearchAgency_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchAgency.Text.Trim();

            if (searchText == "")
            {
                agencyTable.DefaultView.RowFilter = "";
            }
            else
            {
                searchText = searchText.Replace("'", "''");

                agencyTable.DefaultView.RowFilter =
                    "[Agency Name] LIKE '%" + searchText + "%'";
            }
        }

        // SELECT AGENCY FROM TABLE
        private void dgvAgencies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAgencies.Rows[e.RowIndex];

                txtAgencyName.Text = row.Cells["Agency Name"].Value.ToString();
                txtRepresentativePerson.Text = row.Cells["Representative Name"].Value.ToString();
                txtPhoneNUmber.Text = row.Cells["Phone Number"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
                txtEmailAddress.Text = row.Cells["Email Address"].Value.ToString();
                txtAreaOperation.Text = row.Cells["Area of Operation"].Value.ToString();
            }
        }

        // FORM LOAD EVENT
        private void AgencyForm_Load(object sender, EventArgs e)
        {
        }
    }
}