using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace RetailSync
{
    public partial class Log : Form
    {
        string connectionString = "Data Source=DESKTOP-TUS7DBQ;Initial Catalog=RetailSync;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public Log()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            Session.CurrentUser = txtusername.Text.Trim();


            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            User user = AuthenticateUser(username, password);

            if (user != null)
            {
                MessageBox.Show("Login successful!");

                this.Hide();
                Dashboard dash = new Dashboard(user.Username, user.Role);
                dash.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        // 🔐 Authenticate using SHA256 password hash
        private User AuthenticateUser(string username, string password)
        {
            string query = "SELECT * FROM usersTbl WHERE username = @username";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string storedHash = reader["passwordHash"].ToString();

                    if (VerifyPassword(password, storedHash))
                    {
                        return new User
                        {
                            UserId = Convert.ToInt32(reader["userId"]),
                            Username = reader["username"].ToString(),
                            PasswordHash = storedHash,
                            Role = reader["role"].ToString()
                        };
                    }
                }
            }

            return null; // Login failed
        }

        // ✔ Verifies the input password with stored SHA-256 hash
        private bool VerifyPassword(string password, string storedHash)
        {
            string inputHash = ComputeSha256Hash(password);
            return inputHash == storedHash;
        }

        // 🔐 Hash password using SHA-256
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        private void btnOpenReg_Click(object sender, EventArgs e)
        {

        
            Register regForm = new Register();
            regForm.ShowDialog();
        }

    }
}

    // ✅ User class representing the user from usersTbl
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
    }



