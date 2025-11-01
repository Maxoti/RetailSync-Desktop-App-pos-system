using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Register : Form
    {
        string connectionString = "Data Source=DESKTOP-TUS7DBQ;Initial Catalog=RetailSync;Integrated Security=True;TrustServerCertificate=True";

        public Register()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {


       
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;
                string role = cmbRole.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
                {
                    MessageBox.Show("All fields are required.");
                    return;
                }

                string passwordHash = ComputeSha256Hash(password);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand checkUser = new SqlCommand("SELECT COUNT(*) FROM UsersTbl WHERE Username = @username", conn);
                    checkUser.Parameters.AddWithValue("@username", username);
                    int exists = (int)checkUser.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand("INSERT INTO UsersTbl (Username, PasswordHash, Role) VALUES (@username, @passwordHash, @role)", conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                    cmd.Parameters.AddWithValue("@role", role);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User registered successfully!");

                    this.Close(); // Optional: Close form after successful registration
                }
            }

            private string ComputeSha256Hash(string rawData)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                    return BitConverter.ToString(bytes).Replace("-", "").ToLower();
                }
            }

       

        private void Register_Load(object sender, EventArgs e)
        {
        
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Cashier");
            cmbRole.Items.Add("Manager");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Log log = new Log();
            log.Show();
            Register register = new Register();
            register.Hide();
        }
    }
}
    


    

