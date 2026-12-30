using System;
using System.Data;
using System.Windows.Forms;

namespace form1
{
    public partial class VictimForm : Form
    {
        private DataTable victimTable;
        private DataRow selectedVictim;

        public VictimForm()
        {
            InitializeComponent();

            victimTable = new DataTable();

            victimTable.Columns.Add("Victim Name");
            victimTable.Columns.Add("Contact");
            victimTable.Columns.Add("Location");
            victimTable.Columns.Add("Affected Disaster");
            victimTable.Columns.Add("Victim Status");
            victimTable.Columns.Add("Assistance Needed");

            dgvVictims.DataSource = victimTable;
            dgvVictims.AllowUserToAddRows = false;
            dgvVictims.ReadOnly = true;
            dgvVictims.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVictims.MultiSelect = false;

            btnAddVictim.Click += btnAddVictim_Click;
            btnUpdateVictim.Click += btnUpdateVictim_Click;
            btnDeleteVictim.Click += btnDeleteVictim_Click;
            btnClearVictim.Click += btnClearVictim_Click;
            btnSearchVictim.Click += btnSearchVictim_Click;

            dgvVictims.CellClick += dgvVictims_CellClick;
        }

        private void btnAddVictim_Click(object sender, EventArgs e)
        {
            if (txtVictimName.Text.Trim() == "" ||
                txtContact.Text.Trim() == "" ||
                txtLocation.Text.Trim() == "" ||
                txtAffectedDisaster.Text.Trim() == "" ||
                txtSEverity.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            victimTable.Rows.Add(
                txtVictimName.Text.Trim(),
                txtContact.Text.Trim(),
                txtLocation.Text.Trim(),
                txtAffectedDisaster.Text.Trim(),
                txtSEverity.Text.Trim(),
                txtDescription.Text.Trim()
            );

            MessageBox.Show("Victim registered successfully!");
            ClearFields();
        }

        private void btnUpdateVictim_Click(object sender, EventArgs e)
        {
            if (selectedVictim == null)
            {
                MessageBox.Show("Please select a victim record first.");
                return;
            }

            if (txtVictimName.Text.Trim() == "" ||
                txtContact.Text.Trim() == "" ||
                txtLocation.Text.Trim() == "" ||
                txtAffectedDisaster.Text.Trim() == "" ||
                txtSEverity.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this victim record?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                selectedVictim["Victim Name"] = txtVictimName.Text.Trim();
                selectedVictim["Contact"] = txtContact.Text.Trim();
                selectedVictim["Location"] = txtLocation.Text.Trim();
                selectedVictim["Affected Disaster"] = txtAffectedDisaster.Text.Trim();
                selectedVictim["Victim Status"] = txtSEverity.Text.Trim();
                selectedVictim["Assistance Needed"] = txtDescription.Text.Trim();

                MessageBox.Show("Victim record updated successfully!");
                ClearFields();
            }
        }

        private void btnDeleteVictim_Click(object sender, EventArgs e)
        {
            if (selectedVictim == null)
            {
                MessageBox.Show("Please select a victim record first.");
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this victim record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                victimTable.Rows.Remove(selectedVictim);

                MessageBox.Show("Victim record deleted successfully!");
                ClearFields();
            }
        }

        private void btnClearVictim_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtVictimName.Clear();
            txtContact.Clear();
            txtLocation.Clear();
            txtAffectedDisaster.Clear();
            txtSEverity.Clear();
            txtDescription.Clear();

            selectedVictim = null;
            dgvVictims.ClearSelection();
        }

        private void btnSearchVictim_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchVictim.Text.Trim();

            if (searchText == "")
            {
                victimTable.DefaultView.RowFilter = "";
                return;
            }

            string safeSearch = searchText.Replace("'", "''")
                                          .Replace("[", "[[]")
                                          .Replace("%", "[%]")
                                          .Replace("*", "[*]");

            victimTable.DefaultView.RowFilter =
                "[Victim Name] LIKE '%" + safeSearch + "%'";
        }

        private void dgvVictims_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataRowView rowView =
                    dgvVictims.Rows[e.RowIndex].DataBoundItem as DataRowView;

                if (rowView != null)
                {
                    selectedVictim = rowView.Row;

                    txtVictimName.Text = selectedVictim["Victim Name"].ToString();
                    txtContact.Text = selectedVictim["Contact"].ToString();
                    txtLocation.Text = selectedVictim["Location"].ToString();
                    txtAffectedDisaster.Text = selectedVictim["Affected Disaster"].ToString();
                    txtSEverity.Text = selectedVictim["Victim Status"].ToString();
                    txtDescription.Text = selectedVictim["Assistance Needed"].ToString();
                }
            }
        }
    }
}