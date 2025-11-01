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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace RetailSync
{
    public partial class Inventory_Managementcs : Form
    {
        string loggedInUser = Session.CurrentUser;
        string userRole = Session.UserRole;


        string connectionString = "Data Source=DESKTOP-TUS7DBQ;Initial Catalog=RetailSync;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        private DataTable allProductsTbl;

        public Inventory_Managementcs()
        {
            InitializeComponent();
        }
        private string GetUserRole(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Role FROM UsersTbl WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "";
                }
            }
        }



        private void Inventory_Managementcs_Load(object sender, EventArgs e)
        {
        
            try
            {
                string userRole = GetUserRole(Session.CurrentUser);
                // Restrict access
                if (userRole != "Admin" && userRole != "Manager")
                {
                    MessageBox.Show("You do not have permission to view this module.");
                    this.Close(); // Close the form
                    return;
                }

                LoadProducts();
                LoadInventory();
                LoadStockLog();
                LoadAdjustProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        

        private void LoadAdjustProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, ProductName FROM ProductsTbl", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbProductName.DataSource = dt;
                    cmbProductName.DisplayMember = "ProductName";
                    cmbProductName.ValueMember = "ProductID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading adjustment products: " + ex.Message);
            }
        }

        private void LoadStockLog()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                        SELECT M.MovementDate, P.ProductName, M.MovementType, M.Quantity, M.Description, M.DoneBy
                        FROM StockMovementTbl M
                        JOIN ProductsTbl P ON M.ProductID = P.ProductID
                        ORDER BY M.MovementDate DESC", conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStockLog.DataSource = dt;
                    StyleDataGridViewHeaders(dgvStockLog);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock log: " + ex.Message);
            }
        }
        private void StyleDataGridViewHeaders(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void LoadInventory()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT P.ProductName, I.QuantityInStock, P.ReorderLevel, I.LastUpdated
                FROM InventoryTbl I
                JOIN ProductsTbl P ON I.ProductID = P.ProductID", conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvInventory.DataSource = dt;
                    StyleDataGridViewHeaders(dgvInventory);

                    foreach (DataGridViewRow row in dgvInventory.Rows)
                    {
                        // Skip empty new row placeholder
                        if (row.IsNewRow) continue;

                        int qty = row.Cells["QuantityInStock"].Value != DBNull.Value
                            ? Convert.ToInt32(row.Cells["QuantityInStock"].Value)
                            : 0;

                        int reorder = row.Cells["ReorderLevel"].Value != DBNull.Value
                            ? Convert.ToInt32(row.Cells["ReorderLevel"].Value)
                            : 0;

                        if (qty <= reorder)
                        {
                            row.DefaultCellStyle.BackColor = Color.OrangeRed;
                            row.DefaultCellStyle.ForeColor = Color.White;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
        }



        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, ProductName FROM ProductsTbl", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // ✅ Store it in the class-level variable
                    allProductsTbl = dt;

                    // ✅ Bind ComboBox
                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "ProductName";
                    cmbProduct.ValueMember = "ProductID";

                    // ✅ Optionally filter if needed
                    BindFilteredProducts(allProductsTbl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void BindFilteredProducts(DataTable filteredTable)
        {
            cmbProduct.DataSource = null;
            cmbProduct.Items.Clear();

            cmbProduct.DataSource = filteredTable;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";

            cmbProduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProduct.AutoCompleteSource = AutoCompleteSource.ListItems;
        }


        private void btnStock_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProduct.SelectedItem == null || nudQuantity.Value <= 0)
                {
                    MessageBox.Show("Please select a product and enter valid quantity.");
                    return;
                }

                int productId = Convert.ToInt32(cmbProduct.SelectedValue);
                int qty = (int)nudQuantity.Value;
                string note = txtNotes.Text.Trim();
                string username = loggedInUser;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand updateInventory = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM InventoryTbl WHERE ProductID = @ProductID)
                            UPDATE InventoryTbl 
                            SET QuantityInStock = QuantityInStock + @Qty, LastUpdated = GETDATE()
                            WHERE ProductID = @ProductID
                        ELSE
                            INSERT INTO InventoryTbl (ProductID, QuantityInStock) 
                            VALUES (@ProductID, @Qty);", conn);

                    updateInventory.Parameters.AddWithValue("@ProductID", productId);
                    updateInventory.Parameters.AddWithValue("@Qty", qty);
                    updateInventory.ExecuteNonQuery();

                    SqlCommand logMovement = new SqlCommand(@"
                        INSERT INTO StockMovementTbl (ProductID, MovementType, Quantity, Description, DoneBy)
                        VALUES (@ProductID, 'Stock-In', @Qty, @Desc, @User);", conn);

                    logMovement.Parameters.AddWithValue("@ProductID", productId);
                    logMovement.Parameters.AddWithValue("@Qty", qty);
                    logMovement.Parameters.AddWithValue("@Desc", string.IsNullOrEmpty(note) ? "Manual stock in" : note);
                    logMovement.Parameters.AddWithValue("@User", username);
                    logMovement.ExecuteNonQuery();
                }

                MessageBox.Show("Stock updated successfully.");
                LoadInventory();
                LoadStockLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during stock-in: " + ex.Message);
            }
        }

        private void btnAdjustment_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProductName.SelectedItem == null || nuDAdjustment.Value == 0)
                {
                    MessageBox.Show("Please select a product and enter a non-zero quantity.");
                    return;
                }

                int productId = Convert.ToInt32(cmbProductName.SelectedValue);
                int qty = (int)nuDAdjustment.Value;
                string reason = txtReason.Text.Trim();
                string username = loggedInUser;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand checkStock = new SqlCommand(@"
                        SELECT ISNULL(QuantityInStock, 0) 
                        FROM InventoryTbl 
                        WHERE ProductID = @ProductID", conn);
                    checkStock.Parameters.AddWithValue("@ProductID", productId);

                    int currentStock = Convert.ToInt32(checkStock.ExecuteScalar());
                    int newStock = currentStock + qty;

                    if (newStock < 0)
                    {
                        MessageBox.Show("Adjustment would result in negative stock. Action aborted.");
                        return;
                    }

                    SqlCommand adjustStock = new SqlCommand(@"
                        UPDATE InventoryTbl
                        SET QuantityInStock = QuantityInStock + @Qty, LastUpdated = GETDATE()
                        WHERE ProductID = @ProductID;", conn);

                    adjustStock.Parameters.AddWithValue("@Qty", qty);
                    adjustStock.Parameters.AddWithValue("@ProductID", productId);
                    adjustStock.ExecuteNonQuery();

                    SqlCommand log = new SqlCommand(@"
                        INSERT INTO StockMovementTbl (ProductID, MovementType, Quantity, Description, DoneBy)
                        VALUES (@ProductID, 'Adjustment', @Qty, @Reason, @User);", conn);

                    log.Parameters.AddWithValue("@ProductID", productId);
                    log.Parameters.AddWithValue("@Qty", qty);
                    log.Parameters.AddWithValue("@Reason", string.IsNullOrEmpty(reason) ? "Manual adjustment" : reason);
                    log.Parameters.AddWithValue("@User", username);
                    log.ExecuteNonQuery();
                }

                MessageBox.Show("Stock adjusted successfully.");
                LoadInventory();
                LoadStockLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during stock adjustment: " + ex.Message);
            }
        }

       

        private void cmbProduct_DropDown(object sender, EventArgs e)
        {
            LoadProduct();
        }
        private void LoadProduct()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, ProductName FROM ProductsTbl", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbProduct.DataSource = null;
                    cmbProduct.Items.Clear();

                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "ProductName";
                    cmbProduct.ValueMember = "ProductID";

                    cmbProduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cmbProduct.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            catch (AccessViolationException ex)
            {
                MessageBox.Show("Critical memory access issue: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("General error loading products: " + ex.Message);
            }
        }

        private void txtproduct_TextChanged(object sender, EventArgs e)
        {
        
            if (allProductsTbl == null) return;

            string filterText = txtproduct.Text.Trim().Replace("'", "''"); // Escape single quotes

            DataView dv = new DataView(allProductsTbl);
            dv.RowFilter = $"ProductName LIKE '%{filterText}%'";

            cmbProduct.DataSource = dv;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
        }

    }
}

