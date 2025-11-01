using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailSync
{

    public partial class TranscHist : Form
    {
        string connectionString = "Data Source=DESKTOP-TUS7DBQ;Initial Catalog=RetailSync;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public TranscHist()
        {
            InitializeComponent();
        }

        private void dgvTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {


            try
            {
                string keyword = txtSearch.Text.Trim(); // A TextBox for entering the product name

                if (string.IsNullOrEmpty(keyword))
                {
                    MessageBox.Show("Enter a product name to search.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT t.TransactionID, t.productName, t.quantity, t.unitPrice, t.totalPrice, s.SaleDate, s.SoldBy
                FROM transactionsTbl t
                INNER JOIN SalesTbl s ON t.SaleID = s.SaleID
                WHERE t.productName LIKE @keyword";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvTransactions.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No matching products found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }











        private void btnRefresh_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    s.SaleID, 
                    s.SaleDate, 
                    s.SoldBy, 
                    s.TotalAmount
                FROM SalesTbl s
                WHERE s.SoldBy = @soldBy
                ORDER BY s.SaleDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@soldBy", Session.CurrentUser);  // Automatically the cashier

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvTransactions.DataSource = dt;

                        // Update total sales
                        decimal total = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            total += Convert.ToDecimal(row["TotalAmount"]);
                        }

                        lblTotalSales.Text = "Total Sales: KES " + total.ToString("N2");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowSales_Click(object sender, EventArgs e)
        {

            try
            {
                DateTime startDate = dtpStart.Value.Date;
                DateTime endDate = dtpEnd.Value.Date.AddDays(1).AddTicks(-1); // to include the full day

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT SaleID, SaleDate, TotalAmount, SoldBy 
                FROM SalesTbl
                WHERE SaleDate BETWEEN @StartDate AND @EndDate
                ORDER BY SaleDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvTransactions.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TranscHist_Load(object sender, EventArgs e)
        {
            StyleDataGridViewHeaders(dgvTransactions);
        }
     private void StyleDataGridViewHeaders(DataGridView dgvTransactions)
        {
            dgvTransactions.EnableHeadersVisualStyles = false;
            dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTransactions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTransactions.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
    }
}




    


