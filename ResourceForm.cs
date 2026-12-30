using System;
using System.Data;
using System.Windows.Forms;

namespace form1
{
    public partial class ResourceForm : Form
    {
        private DataTable resourceTable;

        public ResourceForm()
        {
            InitializeComponent();

            // Create the resource table
            resourceTable = new DataTable();

            resourceTable.Columns.Add("Resource Name");
            resourceTable.Columns.Add("Resource Type");
            resourceTable.Columns.Add("Quantity", typeof(int));
            resourceTable.Columns.Add("Resource Location");
            resourceTable.Columns.Add("Resource Status");
            resourceTable.Columns.Add("Description");

            // Connect the table to the DataGridView
            dgvResources.DataSource = resourceTable;

            // Configure the DataGridView
            dgvResources.AllowUserToAddRows = false;
            dgvResources.ReadOnly = true;
            dgvResources.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResources.MultiSelect = false;

            // Connect button events
            btnAddResource.Click += btnAddResource_Click;
            btnUpdateResource.Click += btnUpdateResource_Click;
            btnDeleteResource.Click += btnDeleteResource_Click;
            btnClearResource.Click += btnClearResource_Click;
            btnSearchResource.Click += btnSearchResource_Click;

            // Connect table selection event
            dgvResources.CellClick += dgvResources_CellClick;
        }

        // ADD RESOURCE
        private void btnAddResource_Click(object sender, EventArgs e)
        {
            if (txtResourceName.Text.Trim() == "" ||
                txtResourceType.Text.Trim() == "" ||
                txtQuantity.Text.Trim() == "" ||
                txtResourceLocation.Text.Trim() == "" ||
                txtResourceStatus.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            int quantity;

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid non-negative quantity.");
                return;
            }

            resourceTable.Rows.Add(
                txtResourceName.Text,
                txtResourceType.Text,
                quantity,
                txtResourceLocation.Text,
                txtResourceStatus.Text,
                txtResourceDescription.Text
            );

            MessageBox.Show("Resource added successfully!");

            ClearFields();
        }

        // UPDATE RESOURCE
        private void btnUpdateResource_Click(object sender, EventArgs e)
        {
            if (dgvResources.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a resource to update.");
                return;
            }

            if (txtResourceName.Text.Trim() == "" ||
                txtResourceType.Text.Trim() == "" ||
                txtQuantity.Text.Trim() == "" ||
                txtResourceLocation.Text.Trim() == "" ||
                txtResourceStatus.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            int quantity;

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid non-negative quantity.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this resource?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DataRowView selectedRow =
                    dgvResources.SelectedRows[0].DataBoundItem as DataRowView;

                if (selectedRow != null)
                {
                    selectedRow["Resource Name"] = txtResourceName.Text;
                    selectedRow["Resource Type"] = txtResourceType.Text;
                    selectedRow["Quantity"] = quantity;
                    selectedRow["Resource Location"] = txtResourceLocation.Text;
                    selectedRow["Resource Status"] = txtResourceStatus.Text;
                    selectedRow["Description"] = txtResourceDescription.Text;

                    MessageBox.Show("Resource updated successfully!");

                    ClearFields();
                }
            }
        }

        // DELETE RESOURCE
        private void btnDeleteResource_Click(object sender, EventArgs e)
        {
            if (dgvResources.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a resource to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this resource?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                DataRowView selectedRow =
                    dgvResources.SelectedRows[0].DataBoundItem as DataRowView;

                if (selectedRow != null)
                {
                    selectedRow.Row.Delete();

                    MessageBox.Show("Resource deleted successfully!");

                    ClearFields();
                }
            }
        }

        // CLEAR FIELDS
        private void btnClearResource_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtResourceName.Clear();
            txtResourceType.Clear();
            txtQuantity.Clear();
            txtResourceLocation.Clear();
            txtResourceStatus.Clear();
            txtResourceDescription.Clear();

            dgvResources.ClearSelection();
        }

        // SEARCH RESOURCE
        private void btnSearchResource_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchResource.Text.Trim();

            if (searchText == "")
            {
                resourceTable.DefaultView.RowFilter = "";
            }
            else
            {
                searchText = searchText.Replace("'", "''");

                resourceTable.DefaultView.RowFilter =
                    "[Resource Name] LIKE '%" + searchText + "%'";
            }
        }

        // SELECT RESOURCE FROM TABLE
        private void dgvResources_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvResources.Rows[e.RowIndex];

                txtResourceName.Text = row.Cells["Resource Name"].Value.ToString();
                txtResourceType.Text = row.Cells["Resource Type"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtResourceLocation.Text = row.Cells["Resource Location"].Value.ToString();
                txtResourceStatus.Text = row.Cells["Resource Status"].Value.ToString();
                txtResourceDescription.Text = row.Cells["Description"].Value.ToString();
            }
        }
    }
}