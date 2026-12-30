using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace form1
{
    public partial class DashboardForm : Form
    {
        private bool isLoggingOut = false;
        public DashboardForm()
        {
            InitializeComponent();
        }
        private void OpenModule(Form module)
        {
            module.StartPosition = FormStartPosition.CenterScreen;

            module.FormClosed += (sender, e) =>
            {
                this.Show();
            };

            module.Show();
            this.Hide();
        }

        private void btnDisasters_Click(object sender, EventArgs e)
        {
            OpenModule(new DisasterForm());
        }

        private void btnVictims_Click(object sender, EventArgs e)
        {
            OpenModule(new VictimForm());
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            OpenModule(new ReliefRequestForm());
        }

        private void btnResources_Click(object sender, EventArgs e)
        {
            OpenModule(new ResourceForm());
        }

        private void btnAgencies_Click(object sender, EventArgs e)
        {
            OpenModule(new AgencyForm());
        }

        private void btnTeams_Click(object sender, EventArgs e)
        {
            OpenModule(new ResponceTeamForm());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenModule(new ReportsForm());
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void lblSystemTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblDashboardHeading_Click(object sender, EventArgs e)
        {

        }

        private void pnlMainContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
