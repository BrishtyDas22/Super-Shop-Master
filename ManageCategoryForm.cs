using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace supershop
{
    public partial class ManageCategoryForm : Form
    {
        public ManageCategoryForm()
        {
            InitializeComponent();
            LoadCategories(); // Load categories when the form is initialized
        }

        private void LoadCategories()
        {
           

            try
            {
              

                string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                   

                    conn.Open();
                    string query = "SELECT * FROM Categories"; // Adjust the query as needed
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable categoryTable = new DataTable();
                    adapter.Fill(categoryTable);
                    dataGridViewManageCategory.DataSource = categoryTable; // Bind DataTable to DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load categories: " + ex.Message);
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            string searchCategoryName = CtNameTextBox1.Text; // Assuming this is the search TextBox
            try
            {
                string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Categories WHERE Ct_name LIKE @Catname"; // Search query
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Catname", "%" + searchCategoryName + "%"); // Wildcards for search

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable searchResults = new DataTable();
                    adapter.Fill(searchResults);
                    dataGridViewManageCategory.DataSource = searchResults; // Bind search results to DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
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

        private void LogOut_PictureBox_Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignForm sform = new SignForm();
            sform.Show();
        }

        private void ImageBackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SellerDash seldashform = new SellerDash();
            seldashform.Show();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string Ctid = CatIdTextBox.Text.ToString();
            string Catname = CtNameTextBox1.Text;
            string Cdes = CTdesTextBox2.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"))
                {
                    conn.Open();
                    string query = "INSERT INTO Categories ([Ct_Id], [Ct_name], [Ct_des]) VALUES (@Ctid, @Catname, @Cdes)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Ctid", Ctid);
                    cmd.Parameters.AddWithValue("@Catname", Catname);
                    cmd.Parameters.AddWithValue("@Cdes", Cdes);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Category added successfully!");
                    LoadCategories(); // Reload categories after adding
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            string Ctid = CatIdTextBox.Text.ToString();
            string Catname = CtNameTextBox1.Text;
            string Cdes = CTdesTextBox2.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"))
                {
                    conn.Open();
                    string query = "UPDATE Categories SET Ct_name = @Catname, Ct_des = @Cdes WHERE Ct_Id = @Ctid";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Ctid", Ctid);
                    cmd.Parameters.AddWithValue("@Catname", Catname);
                    cmd.Parameters.AddWithValue("@Cdes", Cdes);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Category updated successfully!");
                        LoadCategories(); // Reload categories after updating
                    }
                    else
                    {
                        MessageBox.Show("Category ID not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            string Ctid = CatIdTextBox.Text.ToString();
            string q = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";

            try
            {
                using (SqlConnection conn = new SqlConnection(q))
                {
                    MessageBox.Show("Category");

                    conn.Open();
                    string query = "DELETE FROM Categories WHERE Ct_Id = @Ctid";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Ctid", Ctid);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Category deleted successfully!");
                        LoadCategories(); // Reload categories after deletion
                    }
                    else
                    {
                        MessageBox.Show("Category ID not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        private void dataGridViewManageCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell clicks if needed
        }

        private void ManageCategoryForm_Load(object sender, EventArgs e)
        {

        }
    }
}
