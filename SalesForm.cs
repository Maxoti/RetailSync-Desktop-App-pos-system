using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace RetailSync
{
    public partial class SalesForm : Form
    {
        private PrintDocument printDocument = new PrintDocument();
        private string receiptText = "";
        private decimal amountGiven = 0;
        private decimal balance = 0;
        private decimal vatRate = 0.16m; // 16% VAT (Kenya standard rate)
        private decimal subtotal = 0;
        private decimal vatAmount = 0;
        private decimal totalWithVat = 0;

        string connectionString = "Data Source=DESKTOP-TUS7DBQ;Initial Catalog=RetailSync;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        private DataTable allProductsTbl;

        public SalesForm()
        {
            InitializeComponent();
            printDocument.PrintPage += new PrintPageEventHandler(PrintReceipt);
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            StyleDataGridViewHeaders(dgvCart);
            dgvCart.ColumnCount = 4;
            dgvCart.Columns[0].Name = "Product Name";
            dgvCart.Columns[1].Name = "Quantity";
            dgvCart.Columns[2].Name = "Unit Price";
            dgvCart.Columns[3].Name = "Total";
            dgvCart.AllowUserToAddRows = false;

            LoadProducts(); // ✅ Load full product list on form load
        }

        private void StyleDataGridViewHeaders(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, ProductName FROM ProductsTbl", conn);
                    allProductsTbl = new DataTable();
                    da.Fill(allProductsTbl);

                    BindFilteredProducts(allProductsTbl); // bind initial full list
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void BindFilteredProducts(DataTable dt)
        {
            cmbProducts.DataSource = null;
            cmbProducts.Items.Clear();

            cmbProducts.DataSource = dt;
            cmbProducts.DisplayMember = "ProductName";
            cmbProducts.ValueMember = "ProductID";

            cmbProducts.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProducts.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            if (allProductsTbl == null || allProductsTbl.Rows.Count == 0)
                return;

            string filterText = txtsearch.Text.Trim().Replace("'", "''");
            DataView dv = new DataView(allProductsTbl);
            dv.RowFilter = $"ProductName LIKE '%{filterText}%'";

            BindFilteredProducts(dv.ToTable());
        }

        private void btnAddtoCart_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please select a product and enter quantity.");
                return;
            }

            string product = cmbProducts.Text;
            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            try
            {
                decimal unitPrice = GetPriceFromDatabase(product);
                decimal total = unitPrice * quantity;

                dgvCart.Rows.Add(product, quantity, unitPrice, total);
                UpdateTotalAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving product price: " + ex.Message);
            }
        }

        private decimal GetPriceFromDatabase(string productName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Price FROM ProductsTbl WHERE ProductName = @name";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", productName);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToDecimal(result) : throw new Exception("Product not found.");
                }
            }
        }

        private void UpdateTotalAmount()
        {
            subtotal = 0;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                subtotal += Convert.ToDecimal(row.Cells["Total"].Value);
            }

            // Calculate VAT and total
            vatAmount = subtotal * vatRate;
            totalWithVat = subtotal + vatAmount;

            txtTotal.Text = totalWithVat.ToString("F2");
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            dgvCart.Rows.Clear();
            txtTotal.Text = "0.00";
            subtotal = 0;
            vatAmount = 0;
            totalWithVat = 0;
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            // Show payment method selection dialog
            ShowPaymentMethodDialog();
        }

        // Payment Method Selection Dialog
        private void ShowPaymentMethodDialog()
        {
            Form paymentForm = new Form()
            {
                Text = "Select Payment Method",
                Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            // Title
            Label lblTitle = new Label()
            {
                Text = "Choose Payment Method",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(300, 30),
                ForeColor = Color.DarkBlue
            };

            // Order summary
            Label lblOrderSummary = new Label()
            {
                Text = $"Order Total: KES {totalWithVat:F2}\nVAT Included: KES {vatAmount:F2}",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 60),
                Size = new Size(300, 40),
                ForeColor = Color.DarkGreen
            };

            // Payment method label
            Label lblPaymentMethod = new Label()
            {
                Text = "Select Payment Method:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 110),
                Size = new Size(200, 25)
            };

            // Payment method combobox
            ComboBox cmbPaymentMethod = new ComboBox()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 140),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPaymentMethod.Items.AddRange(new string[] { "Cash", "M-PESA", "Card" });
            cmbPaymentMethod.SelectedIndex = 0; // Default to Cash

            // Proceed button
            Button btnProceed = new Button()
            {
                Text = "Proceed",
                Location = new Point(240, 140),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // Cancel button
            Button btnCancel = new Button()
            {
                Text = "Cancel",
                Location = new Point(240, 180),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // Event handlers
            btnProceed.Click += (s, e) => {
                string selectedMethod = cmbPaymentMethod.SelectedItem.ToString();
                paymentForm.Close();
                ProcessPayment(selectedMethod);
            };

            btnCancel.Click += (s, e) => paymentForm.Close();

            // Add controls
            paymentForm.Controls.AddRange(new Control[] {
                lblTitle, lblOrderSummary, lblPaymentMethod, cmbPaymentMethod, btnProceed, btnCancel
            });

            paymentForm.ShowDialog();
        }

        private void ProcessPayment(string paymentMethod)
        {
            switch (paymentMethod)
            {
                case "Cash":
                    ProcessCashPayment();
                    break;
                case "M-PESA":
                    ProcessMpesaPayment();
                    break;
                case "Card":
                    ProcessCardPayment();
                    break;
            }
        }

        private void ProcessCashPayment()
        {
            string input = Interaction.InputBox("Enter amount given by customer:", "Cash Payment", totalWithVat.ToString("F2"));
            if (!decimal.TryParse(input, out amountGiven) || amountGiven < totalWithVat)
            {
                DialogResult retry = MessageBox.Show(
                    "Invalid amount or insufficient cash. Would you like to try again?",
                    "Payment Error",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (retry == DialogResult.Yes)
                {
                    ProcessCashPayment();
                }
                return;
            }

            CompleteSale("Cash");
        }

        private void ProcessMpesaPayment()
        {
            // Create M-PESA payment form
            Form mpesaForm = new Form()
            {
                Text = "M-PESA Payment",
                Size = new Size(400, 250),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            Label lblTitle = new Label()
            {
                Text = "M-PESA Payment",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(200, 30),
                ForeColor = Color.Green
            };

            Label lblAmount = new Label()
            {
                Text = $"Amount: KES {totalWithVat:F2}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 60),
                Size = new Size(200, 25),
                ForeColor = Color.DarkGreen
            };

            Label lblPhone = new Label()
            {
                Text = "Enter Phone Number:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 100),
                Size = new Size(150, 25)
            };

            TextBox txtPhoneNumber = new TextBox()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 130),
                Size = new Size(200, 25),
                Text = "254XXXXXXXXX",
                ForeColor = Color.Gray
            };

            // Add placeholder functionality
            txtPhoneNumber.Enter += (s, e) => {
                if (txtPhoneNumber.Text == "254XXXXXXXXX")
                {
                    txtPhoneNumber.Text = "";
                    txtPhoneNumber.ForeColor = Color.Black;
                }
            };

            txtPhoneNumber.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                {
                    txtPhoneNumber.Text = "254XXXXXXXXX";
                    txtPhoneNumber.ForeColor = Color.Gray;
                }
            };

            Button btnSendSTK = new Button()
            {
                Text = "Send STK Push",
                Location = new Point(240, 130),
                Size = new Size(120, 30),
                BackColor = Color.Green,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Button btnCancelMpesa = new Button()
            {
                Text = "Cancel",
                Location = new Point(240, 170),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnSendSTK.Click += async (s, e) => {
                string phone = txtPhoneNumber.Text.Trim();
                if (string.IsNullOrEmpty(phone) || phone == "254XXXXXXXXX")
                {
                    MessageBox.Show("Please enter phone number.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnSendSTK.Enabled = false;
                btnSendSTK.Text = "Sending...";

                try
                {
                    bool stkSuccess = await SendSTKPush(phone, totalWithVat);

                    if (stkSuccess)
                    {
                        mpesaForm.Close();

                        // Show waiting dialog
                        DialogResult waitResult = MessageBox.Show(
                            "STK Push sent successfully!\nCustomer should check their phone and enter PIN.\n\nClick OK when payment is complete, or Cancel to retry.",
                            "Waiting for Payment",
                            MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Information
                        );

                        if (waitResult == DialogResult.OK)
                        {
                            // Simulate payment confirmation (in real app, you'd verify via callback)
                            DialogResult confirmResult = MessageBox.Show(
                                "Has the customer completed the M-PESA payment?",
                                "Confirm Payment",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            if (confirmResult == DialogResult.Yes)
                            {
                                amountGiven = totalWithVat; // For M-PESA, amount given equals total
                                CompleteSale("M-PESA");
                            }
                            else
                            {
                                MessageBox.Show("Payment cancelled. Please try again.", "Payment Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    else
                    {
                        btnSendSTK.Enabled = true;
                        btnSendSTK.Text = "Send STK Push";
                    }
                }
                catch (Exception ex)
                {
                    btnSendSTK.Enabled = true;
                    btnSendSTK.Text = "Send STK Push";
                    MessageBox.Show($"Error processing M-PESA payment: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancelMpesa.Click += (s, e) => mpesaForm.Close();

            mpesaForm.Controls.AddRange(new Control[] {
                lblTitle, lblAmount, lblPhone, txtPhoneNumber, btnSendSTK, btnCancelMpesa
            });

            mpesaForm.ShowDialog();
        }

        private void ProcessCardPayment()
        {
            DialogResult result = MessageBox.Show(
                $"Please process card payment for KES {totalWithVat:F2}\n\nHas the payment been processed successfully?",
                "Card Payment",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            switch (result)
            {
                case DialogResult.Yes:
                    amountGiven = totalWithVat; // For card, amount given equals total
                    CompleteSale("Card");
                    break;
                case DialogResult.No:
                    MessageBox.Show("Card payment failed. Please try again.", "Payment Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case DialogResult.Cancel:
                    // Return to payment selection
                    ShowPaymentMethodDialog();
                    break;
            }
        }

        private async Task<bool> SendSTKPush(string phoneNumber, decimal amount)
        {
            try
            {
                // Format phone number
                if (!phoneNumber.StartsWith("254"))
                {
                    if (phoneNumber.StartsWith("0"))
                        phoneNumber = "254" + phoneNumber.Substring(1);
                    else if (phoneNumber.StartsWith("7") || phoneNumber.StartsWith("1"))
                        phoneNumber = "254" + phoneNumber;
                }

                string consumerKey = "uAaaoAHSM17pYTDmtAGWRjTywrdLcAKdLutsnKtfrm6K9G3m";
                string consumerSecret = "RXsS3wytRjAhRAkFiqmF2CyYqkU99295153Nxa7gLxCY10gQenrLtvmtRRsIywJa";
                string shortCode = "174379";
                string passkey = "bfb279f9aa9bdbcf158e97dd71a467cd2e0c893059b10f78e6b72ada1ed2c919";
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                string password = Convert.ToBase64String(Encoding.UTF8.GetBytes(shortCode + passkey + timestamp));

                HttpClient client = new HttpClient();

                // Get access token
                var byteArray = Encoding.ASCII.GetBytes($"{consumerKey}:{consumerSecret}");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                var tokenResponse = await client.GetAsync("https://sandbox.safaricom.co.ke/oauth/v1/generate?grant_type=client_credentials");
                string tokenContent = await tokenResponse.Content.ReadAsStringAsync();
                dynamic tokenResult = JsonConvert.DeserializeObject(tokenContent);
                string accessToken = tokenResult.access_token;

                // Prepare STK push request
                var requestPayload = new
                {
                    BusinessShortCode = shortCode,
                    Password = password,
                    Timestamp = timestamp,
                    TransactionType = "CustomerPayBillOnline",
                    Amount = amount,
                    PartyA = phoneNumber,
                    PartyB = shortCode,
                    PhoneNumber = phoneNumber,
                    CallBackURL = "https://mycallbackurl.com/path",
                    AccountReference = "RetailSyncPOS",
                    TransactionDesc = "Payment for goods"
                };

                string json = JsonConvert.SerializeObject(requestPayload);
                HttpRequestMessage stkRequest = new HttpRequestMessage(HttpMethod.Post, "https://sandbox.safaricom.co.ke/mpesa/stkpush/v1/processrequest");
                stkRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                stkRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.SendAsync(stkRequest);
                string resultContent = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(resultContent);

                if (result.ResponseCode == "0")
                {
                    return true;
                }
                else
                {
                    MessageBox.Show($"STK Push failed: {result.ResponseDescription}", "M-PESA Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"M-PESA Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void CompleteSale(string paymentMethod)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    int saleId;

                    // Insert into SalesTbl with PaymentMethod - THIS TABLE SHOULD HAVE PaymentMethod COLUMN
                    string salesQuery = @"
                        INSERT INTO SalesTbl (SaleDate, TotalAmount, SoldBy, PaymentMethod)
                        OUTPUT INSERTED.SaleID
                        VALUES (@SaleDate, @TotalAmount, @SoldBy, @PaymentMethod);";

                    using (SqlCommand salesCmd = new SqlCommand(salesQuery, conn, transaction))
                    {
                        salesCmd.Parameters.AddWithValue("@SaleDate", DateTime.Now);
                        salesCmd.Parameters.AddWithValue("@TotalAmount", totalWithVat);
                        salesCmd.Parameters.AddWithValue("@SoldBy", Session.CurrentUser);
                        salesCmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                        saleId = Convert.ToInt32(salesCmd.ExecuteScalar());
                    }

                    StringBuilder receiptBuilder = new StringBuilder();
                    receiptBuilder.AppendLine("      RETAILSYNC MINI MART");
                    receiptBuilder.AppendLine("        RECEIPT");
                    receiptBuilder.AppendLine("     PIN: P051234567M");
                    receiptBuilder.AppendLine("   VAT REG: 12345678901");
                    receiptBuilder.AppendLine("----------------------------------------");
                    receiptBuilder.AppendLine("Item            Qty  Price   Subtotal");

                    // Insert each transaction item - WITHOUT PaymentMethod in transactionsTbl
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string product = row.Cells["Product Name"].Value.ToString();
                            int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                            decimal unitPrice = Convert.ToDecimal(row.Cells["Unit Price"].Value);
                            decimal total = Convert.ToDecimal(row.Cells["Total"].Value);

                            // FIXED: Removed PaymentMethod from transactionsTbl insert
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO transactionsTbl (SaleID, productName, quantity, unitPrice, totalPrice)
                                VALUES (@SaleID, @productName, @quantity, @unitPrice, @totalPrice);", conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@SaleID", saleId);
                                cmd.Parameters.AddWithValue("@productName", product);
                                cmd.Parameters.AddWithValue("@quantity", qty);
                                cmd.Parameters.AddWithValue("@unitPrice", unitPrice);
                                cmd.Parameters.AddWithValue("@totalPrice", total);
                                cmd.ExecuteNonQuery();
                            }

                            receiptBuilder.AppendLine($"{product.PadRight(15)} {qty.ToString().PadLeft(3)}  {unitPrice.ToString("F2").PadLeft(6)}  {total.ToString("F2").PadLeft(8)}");
                        }
                    }

                    balance = amountGiven - totalWithVat;
                    receiptBuilder.AppendLine("----------------------------------------");
                    receiptBuilder.AppendLine($"Subtotal: {subtotal.ToString("F2").PadLeft(28)}");
                    receiptBuilder.AppendLine($"VAT (16%): {vatAmount.ToString("F2").PadLeft(27)}");
                    receiptBuilder.AppendLine("----------------------------------------");
                    receiptBuilder.AppendLine($"Total: {totalWithVat.ToString("F2").PadLeft(31)}");
                    receiptBuilder.AppendLine($"Paid ({paymentMethod}): {amountGiven.ToString("F2").PadLeft(22)}");

                    if (paymentMethod == "Cash" && balance > 0)
                    {
                        receiptBuilder.AppendLine($"Balance: {balance.ToString("F2").PadLeft(30)}");
                    }

                    receiptBuilder.AppendLine("----------------------------------------");
                    receiptBuilder.AppendLine("    VAT INCLUSIVE RECEIPT");
                    receiptBuilder.AppendLine($"Payment Method: {paymentMethod}");
                    receiptBuilder.AppendLine("Thank you for shopping with us!");
                    receiptBuilder.AppendLine("Date: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                    receiptText = receiptBuilder.ToString();
                    transaction.Commit();

                    // Clear cart
                    dgvCart.Rows.Clear();
                    txtTotal.Text = "0.00";
                    subtotal = 0;
                    vatAmount = 0;
                    totalWithVat = 0;

                    // Show receipt preview with printing options
                    ShowReceiptPreviewWithPrintOptions();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Transaction failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShowReceiptPreviewWithPrintOptions()
        {
            // Create a custom form for receipt preview
            Form receiptForm = new Form()
            {
                Text = "Receipt Preview",
                Size = new Size(450, 500),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            // Title label
            Label lblTitle = new Label()
            {
                Text = "Receipt Preview",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(200, 30),
                ForeColor = Color.DarkBlue
            };

            // Receipt content textbox
            TextBox txtReceipt = new TextBox()
            {
                Text = receiptText,
                Font = new Font("Courier New", 9),
                Location = new Point(10, 50),
                Size = new Size(410, 300),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // VAT Info label
            Label lblVatInfo = new Label()
            {
                Text = $"VAT Rate: {(vatRate * 100):F1}% | Subtotal: {subtotal:F2} | VAT: {vatAmount:F2}",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(10, 355),
                Size = new Size(410, 20),
                ForeColor = Color.DarkGreen,
                BackColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Button btnPrint = new Button()
            {
                Text = "🖨️ Print",
                Location = new Point(10, 370),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Print Preview button
            Button btnPrintPreview = new Button()
            {
                Text = "👁️ Preview",
                Location = new Point(110, 370),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Print Options button
            Button btnPrintOptions = new Button()
            {
                Text = "⚙️ Options",
                Location = new Point(210, 370),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Close button
            Button btnClose = new Button()
            {
                Text = "❌ Close",
                Location = new Point(320, 370),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Event handlers
            btnPrint.Click += (s, e) => HandlePrintWithConfirmation(receiptForm);
            btnPrintPreview.Click += (s, e) => HandlePrintPreview();
            btnPrintOptions.Click += (s, e) => HandlePrintOptions(receiptForm);
            btnClose.Click += (s, e) => HandleCloseWithPrintPrompt(receiptForm);

            // Add controls to form
            receiptForm.Controls.AddRange(new Control[] { lblTitle, txtReceipt, lblVatInfo, btnPrint, btnPrintPreview, btnPrintOptions, btnClose });

            // Show the form
            receiptForm.ShowDialog();
        }

        private void HandlePrintWithConfirmation(Form parentForm)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to print this receipt now?",
                "Print Confirmation",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            switch (result)
            {
                case DialogResult.Yes:
                    try
                    {
                        printDocument.Print();
                        MessageBox.Show("Receipt printed successfully!", "Print Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        HandlePrintError(ex);
                    }
                    break;
                case DialogResult.No:
                    MessageBox.Show("Print cancelled.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
                case DialogResult.Cancel:
                    // Do nothing
                    break;
            }
        }

        private void HandlePrintPreview()
        {
            DialogResult result = MessageBox.Show(
                "Would you like to preview the receipt before printing?",
                "Print Preview",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                    previewDialog.Document = printDocument;
                    previewDialog.WindowState = FormWindowState.Maximized;
                    previewDialog.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error showing print preview:\n{ex.Message}",
                        "Preview Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void HandlePrintOptions(Form parentForm)
        {
            DialogResult result = MessageBox.Show(
                "Choose your printing option:\n\n" +
                "• YES = Quick Print (Default Printer)\n" +
                "• NO = Select Printer & Settings\n" +
                "• CANCEL = Don't Print",
                "Print Options",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            switch (result)
            {
                case DialogResult.Yes:
                    // Quick print to default printer
                    QuickPrint();
                    break;
                case DialogResult.No:
                    // Print with printer selection dialog
                    PrintWithDialog();
                    break;
                case DialogResult.Cancel:
                    // Don't print
                    break;
            }
        }

        private void QuickPrint()
        {
            try
            {
                printDocument.Print();
                MessageBox.Show("Receipt sent to default printer!", "Quick Print Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                DialogResult retryResult = MessageBox.Show(
                    $"Quick print failed:\n{ex.Message}\n\nWould you like to try with printer selection dialog?",
                    "Print Failed",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (retryResult == DialogResult.Yes)
                {
                    PrintWithDialog();
                }
            }
        }

        private void PrintWithDialog()
        {
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    printDocument.Print();
                    MessageBox.Show("Receipt printed successfully!", "Print Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    HandlePrintError(ex);
                }
            }
        }

        private void HandlePrintError(Exception ex)
        {
            DialogResult errorResult = MessageBox.Show(
                $"An error occurred while printing:\n\n{ex.Message}\n\nWould you like to try again?",
                "Print Error",
                MessageBoxButtons.RetryCancel,
                MessageBoxIcon.Error
            );

            if (errorResult == DialogResult.Retry)
            {
                PrintWithDialog(); // Try again with printer dialog
            }
        }

        // Method to change VAT rate
        private void ChangeVATRate()
        {
            string input = Interaction.InputBox(
                "Enter new VAT rate (as percentage):\nExample: Enter 16 for 16%",
                "Change VAT Rate",
                (vatRate * 100).ToString("F1")
            );

            if (decimal.TryParse(input, out decimal newRate) && newRate >= 0 && newRate <= 100)
            {
                vatRate = newRate / 100m; // Convert percentage to decimal
                UpdateTotalAmount(); // Recalculate totals
                MessageBox.Show($"VAT rate changed to {newRate:F1}%", "VAT Rate Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (!string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Invalid VAT rate. Please enter a number between 0 and 100.",
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void HandleCloseWithPrintPrompt(Form receiptForm)
        {
            DialogResult result = MessageBox.Show(
                "Would you like to print this receipt before closing?",
                "Print Before Closing?",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            switch (result)
            {
                case DialogResult.Yes:
                    try
                    {
                        printDocument.Print();
                        MessageBox.Show("Receipt printed successfully!", "Print Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        receiptForm.Close();
                    }
                    catch (Exception ex)
                    {
                        HandlePrintError(ex);
                    }
                    break;
                case DialogResult.No:
                    receiptForm.Close();
                    break;
                case DialogResult.Cancel:
                    // Don't close
                    break;
            }
        }

        private void PrintReceipt(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Consolas", 10);
            e.Graphics.DrawString(receiptText, font, Brushes.Black, new PointF(10, 10));
        }
    }
}