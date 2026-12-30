using System;
using System.Data;
using System.Windows.Forms;

namespace form1
{
    public partial class ReliefRequestForm : Form
    {
        private DataTable requestTable;
        private DataRow selectedRequest;

        public ReliefRequestForm()
        {
            InitializeComponent();

            // Create request records table
            requestTable = new DataTable();

            requestTable.Columns.Add("Victim Name");
            requestTable.Columns.Add("Request Type");
            requestTable.Columns.Add("Request Date");
            requestTable.Columns.Add("Request Location");
            requestTable.Columns.Add("Request Status");
            requestTable.Columns.Add("Request Details");

            // Connect table to DataGridView
            dgvRequests.DataSource = requestTable;
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.ReadOnly = true;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.MultiSelect = false;

            // Connect button events
            btnAddRequest.Click += btnAddRequest_Click;
            btnUpdateRequest.Click += btnUpdateRequest_Click;
            btnDeleteRequest.Click += btnDeleteRequest_Click;
            btnClearRequest.Click += btnClearRequest_Click;
            btnSearchRequest.Click += btnSearchRequest_Click;

            // Connect table selection event
            dgvRequests.CellClick += dgvRequests_CellClick;
        }

        // ADD REQUEST
        private void btnAddRequest_Click(object sender, EventArgs e)
        {
            if (txtVictimName.Text.Trim() == "" ||
                txtRequestType.Text.Trim() == "" ||
                txtRequestDate.Text.Trim() == "" ||
                txtRequestLocation.Text.Trim() == "" ||
                txtRequestStatus.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            requestTable.Rows.Add(
                txtVictimName.Text.Trim(),
                txtRequestType.Text.Trim(),
                txtRequestDate.Text.Trim(),
                txtRequestLocation.Text.Trim(),
                txtRequestStatus.Text.Trim(),
                txtRequestDeatils.Text.Trim()
            );

            MessageBox.Show("Relief request registered successfully!");

            ClearFields();
        }

        // UPDATE REQUEST
        private void btnUpdateRequest_Click(object sender, EventArgs e)
        {
            if (selectedRequest == null)
            {
                MessageBox.Show("Please select a request first.");
                return;
            }

            if (txtVictimName.Text.Trim() == "" ||
                txtRequestType.Text.Trim() == "" ||
                txtRequestDate.Text.Trim() == "" ||
                txtRequestLocation.Text.Trim() == "" ||
                txtRequestStatus.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this request?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                selectedRequest["Victim Name"] = txtVictimName.Text.Trim();
                selectedRequest["Request Type"] = txtRequestType.Text.Trim();
                selectedRequest["Request Date"] = txtRequestDate.Text.Trim();
                selectedRequest["Request Location"] = txtRequestLocation.Text.Trim();
                selectedRequest["Request Status"] = txtRequestStatus.Text.Trim();
                selectedRequest["Request Details"] = txtRequestDeatils.Text.Trim();

                MessageBox.Show("Request updated successfully!");

                ClearFields();
            }
        }

        // DELETE REQUEST
        private void btnDeleteRequest_Click(object sender, EventArgs e)
        {
            if (selectedRequest == null)
            {
                MessageBox.Show("Please select a request first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this request?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                requestTable.Rows.Remove(selectedRequest);

                MessageBox.Show("Request deleted successfully!");

                ClearFields();
            }
        }

        // CLEAR BUTTON
        private void btnClearRequest_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // CLEAR INPUT FIELDS
        private void ClearFields()
        {
            txtVictimName.Clear();
            txtRequestType.Clear();
            txtRequestDate.Clear();
            txtRequestLocation.Clear();
            txtRequestStatus.Clear();
            txtRequestDeatils.Clear();

            selectedRequest = null;
            dgvRequests.ClearSelection();
        }

        // SEARCH REQUEST
        private void btnSearchRequest_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchRequest.Text.Trim();

            if (searchText == "")
            {
                requestTable.DefaultView.RowFilter = "";
                return;
            }

            string safeSearch = searchText.Replace("'", "''")
                                          .Replace("[", "[[]")
                                          .Replace("%", "[%]")
                                          .Replace("*", "[*]");

            requestTable.DefaultView.RowFilter =
                "[Victim Name] LIKE '%" + safeSearch + "%'";
        }

        // SELECT REQUEST FROM TABLE
        private void dgvRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataRowView rowView =
                    dgvRequests.Rows[e.RowIndex].DataBoundItem as DataRowView;

                if (rowView != null)
                {
                    selectedRequest = rowView.Row;

                    txtVictimName.Text = selectedRequest["Victim Name"].ToString();
                    txtRequestType.Text = selectedRequest["Request Type"].ToString();
                    txtRequestDate.Text = selectedRequest["Request Date"].ToString();
                    txtRequestLocation.Text = selectedRequest["Request Location"].ToString();
                    txtRequestStatus.Text = selectedRequest["Request Status"].ToString();
                    txtRequestDeatils.Text = selectedRequest["Request Details"].ToString();
                }
            }
        }
    }
}