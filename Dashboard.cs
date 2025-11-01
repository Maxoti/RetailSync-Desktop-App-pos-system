using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Dashboard : Form
    {
        private string currentUser;
        private string currentRole;

        public Dashboard(string username, string role)
        {
            InitializeComponent();
            currentUser = username;
            currentRole = role;
            lblWelcome.Text = $"Welcome, {currentUser} ({currentRole})";
            ApplyRolePermissions();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            // Optional: update UI here if needed
        }

        private void ApplyRolePermissions()
        {
            // Hide all buttons by default
            btnManageusers.Visible = false;
            btnReports.Visible = false;
            btnInvMan.Visible = false;
            btnSales.Visible = false;
            btnProductInfo.Visible = false;
            btnTransactionHistory.Visible = false;

            // Admin sees all
            if (currentRole == "Admin")
            {
                btnManageusers.Visible = true;
                btnReports.Visible = true;
                btnInvMan.Visible = true;
                btnSales.Visible = true;
                btnProductInfo.Visible = true;
                btnTransactionHistory.Visible = true;
            }
            // Manager sees most, except user management
            else if (currentRole == "Manager")
            {
                btnReports.Visible = true;
                btnInvMan.Visible = true;
                btnSales.Visible = true;
                btnProductInfo.Visible = true;
                btnTransactionHistory.Visible = true;
            }
            // Cashier sees only sales
            else if (currentRole == "Cashier")
            {
                btnSales.Visible = true;
            }
        }

        private void LoadForm(Form childForm)
        {
            panelMain.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            childForm.Show(); // ✅ Correct
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnManageusers_Click(object sender, EventArgs e)
        {
            LoadForm(new UserManagementForm());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            LoadForm(new SalesForm());
        }

        private void btnTransactionHistory_Click(object sender, EventArgs e)
        {
            LoadForm(new TranscHist());
        }

        private void btnProductInfo_Click(object sender, EventArgs e)
        {
            LoadForm(new Products());
        }

        private void btnInvMan_Click(object sender, EventArgs e)
        {
            if (currentRole == "Admin" || currentRole == "Manager")
            {
                LoadForm(new Inventory_Managementcs());
            }
            else
            {
                MessageBox.Show("You are not authorized to access Inventory Management.");
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e) { }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void btnLogout_Click(object sender, EventArgs e)
        {

            // Confirm logout
            var confirm = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.Hide(); // Hide the dashboard

                // Optionally clear session data
                Session.CurrentUser = null;

                // Return to login form
                Log loginForm = new Log();
                loginForm.Show();
            }
        }

        

          

        

        private void btnReports_Click(object sender, EventArgs e)
        {
            LoadForm( new SalesReportviewer());
            

        }

    }
}



