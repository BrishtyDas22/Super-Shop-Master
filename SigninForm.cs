using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace supershop
{
    public partial class SigninForm : Form
    {
        public SigninForm()
        {
            InitializeComponent();
        }

        private void label_exit_MouseEnter(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.Crimson;
        }

        private void label_exit_MouseLeave(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.SeaGreen;
        }

        private void label_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            usernameTextBox.Clear();
            passwordTextBox.Clear();
            ShowPassCheckBox.Checked = false;
        }

        private void ImageBackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignForm sform = new SignForm();
            sform.Show();
        }

        private void ShowPassCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPassCheckBox.Checked)
            {
                passwordTextBox.UseSystemPasswordChar = false;
            }
            else
            {
                passwordTextBox.UseSystemPasswordChar = true;
            }
        }

        private void SignInButton_Click(object sender, EventArgs e)
        {
            string Username = usernameTextBox.Text;
            string Password = passwordTextBox.Text;

            // Check for empty fields
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Username or Password cannot be empty.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"))
                {
                    conn.Open();

                    
                    string query = "SELECT UserType FROM UserInfo WHERE [Username] = @Username AND [Password] = @Password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", Username);
                    cmd.Parameters.AddWithValue("@Password", Password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Fetch the UserType and normalize to avoid case-sensitivity issues
                        string userType = reader["UserType"].ToString().Trim().ToLower(); // Trim and convert to lowercase
                        Session.Username = Username;
                        this.Hide(); // Hide the current form
                        switch (userType)
                        {
                            case "admin":
                                AdminDash adminDashboard = new AdminDash();
                                adminDashboard.Show();
                                break;
                            case "seller":
                                SellerDash sellerDashboard = new SellerDash();
                                sellerDashboard.Show();
                                break;
                            case "customer":
                                CustomerDashForm customerDashboard = new CustomerDashForm();
                                customerDashboard.Show();
                                break;
                            default:
                                MessageBox.Show("Unknown User Type!"); // This should not occur if userType is correct
                                break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Wrong Username or Password!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void usernameTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

