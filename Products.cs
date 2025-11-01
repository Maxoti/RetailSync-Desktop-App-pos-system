using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Products : Form
    {
        string connectionString = "Data Source=DESKTOP-TUS7DBQ;Initial Catalog=RetailSync;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Products()
        {
            InitializeComponent();
            this.txtBarcode.KeyDown += new KeyEventHandler(txtBarcode_KeyDown);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // === Validate Fields ===
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please fill in all fields before saving.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // === Check if Barcode Exists ===
                    string checkQuery = "SELECT COUNT(*) FROM ProductsTbl WHERE Barcode = @barcode";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@barcode", txtBarcode.Text.Trim());
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("This barcode already exists.");
                            return;
                        }
                    }

                    // === Format Price ===
                    decimal price = decimal.Parse(txtPrice.Text.Trim());
                    txtPrice.Text = price.ToString("F2");

                    // === Insert New Product ===
                    string insertQuery = @"
                        INSERT INTO ProductsTbl 
                        (Barcode, ProductName, Category, Price, Quantity)
                        VALUES 
                        (@Barcode, @ProductName, @Category, @Price, @Quantity)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Barcode", txtBarcode.Text.Trim());
                        cmd.Parameters.AddWithValue("@ProductName", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtQuantity.Text.Trim()));

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Product inserted successfully!");
                            ClearFields();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting product: " + ex.Message);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtBarcode.Clear();
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtBarcode.Focus();
        }

        private void SearchProductByBarcode(string barcode)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ProductName, Price FROM ProductsTbl WHERE Barcode = @barcode";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@barcode", barcode);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtName.Text = reader["ProductName"].ToString();
                            txtPrice.Text = Convert.ToDecimal(reader["Price"]).ToString("F2");
                            txtQuantity.Focus(); // Move to quantity field automatically
                        }
                        else
                        {
                            MessageBox.Show("No matching product found for the scanned barcode.");
                        }
                    }
                }
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchProductByBarcode(txtBarcode.Text.Trim());
            }
        }
    }
}
