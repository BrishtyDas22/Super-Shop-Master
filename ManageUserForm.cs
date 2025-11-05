using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace supershop
{
    public partial class ManageUserForm : Form
    {
        private int selectedUserId;
        private string selectedUsername;
        private string selectedUStatus;

        public ManageUserForm()
        {
            InitializeComponent();
            LoadUserData();  
        }

        
        private void LoadUserData(string searchText = "")
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";

           
            string query = "SELECT Id, Username, U_status FROM UserInfo";

            
            if (!string.IsNullOrEmpty(searchText))
            {
                query += " WHERE Username LIKE @SearchText OR U_status LIKE @SearchText";
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                   
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        command.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");
                    }

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable userData = new DataTable();
                        userData.Load(reader);
                        dataGridViewManageProduct.DataSource = userData;  
                    }
                }
            }
        }


        private void UpdateUser(int userId, string newUsername, string newUStatus)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";
            string query = "UPDATE UserInfo SET Username = @Username, U_status = @U_status WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", userId);
                    command.Parameters.AddWithValue("@Username", newUsername);
                    command.Parameters.AddWithValue("@U_status", newUStatus);

                    command.ExecuteNonQuery();
                }
            }

            
            LoadUserData();
        }

        
        private void DeleteUser(int userId)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";
            string query = "DELETE FROM UserInfo WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", userId);
                    command.ExecuteNonQuery();
                }
            }

            
            LoadUserData();
        }

        
        private void dataGridViewManageProduct_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewManageProduct.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewManageProduct.SelectedRows[0];
                selectedUserId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                selectedUsername = selectedRow.Cells["Username"].Value.ToString();
                selectedUStatus = selectedRow.Cells["U_status"].Value.ToString();
            }
        }

       
        private void SearchUserTextBox4_TextChanged(object sender, EventArgs e)
        {
            
            LoadUserData(SearchUserTextBox4.Text);
        }

        
        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (selectedUserId > 0)
            {
                
                string newUsername = selectedUsername;  
                string newUStatus = selectedUStatus; 

                UpdateUser(selectedUserId, newUsername, newUStatus);
                MessageBox.Show("User updated successfully.");
            }
        }

        
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (selectedUserId > 0)
            {
                var confirmResult = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    DeleteUser(selectedUserId);
                    MessageBox.Show("User deleted successfully.");
                }
            }
        }

        
        private void Button_Manage_User_Click(object sender, EventArgs e)
        {
            
            LoadUserData(SearchUserTextBox4.Text);
        }

        
        private void LogOut_PictureBox_Button_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            SignForm sform = new SignForm();
            sform.Show();
        }

        private void ImageBackButton_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            AdminDash admindashform = new AdminDash();
            admindashform.Show();
        }

        private void label_exit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ManageUserForm_Load(object sender, EventArgs e)
        {

        }

        private void SearchUserTextBox4_TextChanged_1(object sender, EventArgs e)
        {
            
                string searchText = SearchUserTextBox4.Text;
                string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"; // Replace with your actual connection string

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();


                    
                    string query = "SELECT * FROM UserInfo WHERE Username LIKE '%' + @SearchText + '%'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchText", searchText);


                        using (SqlDataReader reader = command.ExecuteReader())

                        {
                            DataTable results = new DataTable();
                            results.Load(reader);

                            dataGridViewManageProduct.DataSource = results;
                        
                    }
                }
            }
        }

        private void dataGridViewManageProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
