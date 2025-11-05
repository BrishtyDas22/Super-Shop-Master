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

namespace supershop
{
    public partial class CustomerProfileForm : Form
    {
        public CustomerProfileForm()
        {
            InitializeComponent();
        }

        private void ImageBackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerDashForm customersdashForm = new CustomerDashForm();
            customersdashForm.Show();

        }

        private void label_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LogOut_PictureBox_Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignForm sform = new SignForm();
            sform.Show();
        }

        private void label_exit_MouseEnter(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.Crimson;
        }

        private void label_exit_MouseLeave(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.SeaGreen;
        }

        private void CustomerProfileForm_Load(object sender, EventArgs e)
        {
            Button_Seller_Profile.Text = Session.Username+"'s Profile";
        }

        private void Button_Seller_Profile_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            string newUsername = usernameTextBox.Text; 
            string newPassword = passwordTextBox.Text;
            string newPhoneNumber = guna2TextBox1.Text;

        
            if (string.IsNullOrEmpty(newUsername) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(newPhoneNumber))
            {
                MessageBox.Show("All fields are required!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"))
                {
                    conn.Open();

                    string query = "UPDATE UserInfo SET [Username] = @newUsername, [Password] = @newPassword, [Phone Number] = @newPhoneNumber WHERE [Username] = @currentUsername";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@newUsername", newUsername);
                    cmd.Parameters.AddWithValue("@newPassword", newPassword);
                    cmd.Parameters.AddWithValue("@newPhoneNumber", newPhoneNumber);
                    cmd.Parameters.AddWithValue("@currentUsername", Session.Username);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                
                        MessageBox.Show("Profile updated successfully!");

                        Session.Username = newUsername;

                  
                    }
                    else
                    {
                        MessageBox.Show("Update failed. Please try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


    }
}
