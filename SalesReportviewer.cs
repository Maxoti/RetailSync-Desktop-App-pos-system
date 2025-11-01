using Microsoft.Reporting.WinForms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class SalesReportviewer : Form
    {
        string connectionString = "Data Source=DESKTOP-TUS7DBQ;Initial Catalog=RetailSync;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public SalesReportviewer()
        {
            InitializeComponent();
        }

        private void SalesReportviewer_Load(object sender, EventArgs e)
        {
            LoadProducts();
            this.reportViewerSales.RefreshReport();
        }

        private void btnLoadSalesReport_Click(object sender, EventArgs e)
        {
            LoadSalesReport();
        }

        private void LoadSalesReport()
        {
            try
            {
                string selectedProduct = CmbProducts.SelectedValue?.ToString();
                DataTable dt = GetSalesData(selectedProduct);

                string reportPath = Path.Combine(Application.StartupPath, "Report", "SalesReport.rdlc");
                ReportDataSource rds = new ReportDataSource("SalesItem", dt); // match your RDLC dataset name

                reportViewerSales.LocalReport.ReportPath = reportPath;
                reportViewerSales.LocalReport.DataSources.Clear();
                reportViewerSales.LocalReport.DataSources.Add(rds);
                reportViewerSales.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading filtered report: " + ex.Message);
            }
        }
        

        private DataTable GetSalesData(string productFilter = null)
        {
        
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ProductName, Quantity, UnitPrice, (Quantity * UnitPrice) AS Total FROM SalesItemsTbl";

                if (!string.IsNullOrEmpty(productFilter))
                {
                    query += " WHERE ProductName = @ProductName";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(productFilter))
                {
                    cmd.Parameters.AddWithValue("@ProductName", productFilter);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

    

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT ProductName FROM SalesItemsTbl ORDER BY ProductName";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                CmbProducts.DataSource = dt;
                CmbProducts.DisplayMember = "ProductName";
                CmbProducts.ValueMember = "ProductName";
            }
        }

    }
}
