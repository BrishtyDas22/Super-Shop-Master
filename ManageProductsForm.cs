using Guna.UI2.WinForms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace supershop
{
    public partial class ManageProductsForm : Form
    {
        private DataTable productTable; // Declare at the class level

        public ManageProductsForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Product"; // Adjust as necessary
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    productTable = new DataTable(); // Initialize the class-level variable
                    adapter.Fill(productTable);
                    A.DataSource = productTable; // Bind DataTable to DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products: " + ex.Message);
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

        private void ImageBackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SellerDash sell = new SellerDash();
            sell.Show();
        }

        private void LogOut_PictureBox_Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignForm sform = new SignForm();
            sform.Show();
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            string productName = UsernameTextBox1.Text;
            int productPrice = int.Parse(PriceTextBox2.Text);
            int productQuantity = int.Parse(QuanTextBox3.Text);
            string productCategory = CategoryComboBox.Text;
            int productId = int.Parse(ProductIdTextBox.Text);

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"))
                {
                    conn.Open();
                    string checkCategoryQuery = "SELECT COUNT(*) FROM Categories WHERE Ct_name = @CategoryName";
                    SqlCommand checkCategoryCmd = new SqlCommand(checkCategoryQuery, conn);
                    checkCategoryCmd.Parameters.AddWithValue("@CategoryName", productCategory);
                    int categoryExists = (int)checkCategoryCmd.ExecuteScalar();

                    if (categoryExists > 0)
                    {
                        string query = "UPDATE Product SET P_name = @Pname, P_price = @Pprice, P_qun = @Pquantity, P_cate = @Pcategory WHERE P_Id = @Pid";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Pid", productId);
                        cmd.Parameters.AddWithValue("@Pname", productName);
                        cmd.Parameters.AddWithValue("@Pprice", productPrice);
                        cmd.Parameters.AddWithValue("@Pquantity", productQuantity);
                        cmd.Parameters.AddWithValue("@Pcategory", productCategory);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product updated successfully!");
                            LoadProducts();
                        }
                        else
                        {
                            MessageBox.Show("Product ID not found.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("The selected category does not exist. Please enter a valid category.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string productName = UsernameTextBox1.Text;
            int productPrice = int.Parse(PriceTextBox2.Text);
            int productQuantity = int.Parse(QuanTextBox3.Text);
            string productCategory = CategoryComboBox.Text;
            int productId = int.Parse(ProductIdTextBox.Text);

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"))
                {
                    conn.Open();
                    string checkCategoryQuery = "SELECT COUNT(*) FROM Categories WHERE Ct_name = @CategoryName";
                    SqlCommand checkCategoryCmd = new SqlCommand(checkCategoryQuery, conn);
                    checkCategoryCmd.Parameters.AddWithValue("@CategoryName", productCategory);
                    int categoryExists = (int)checkCategoryCmd.ExecuteScalar();

                    if (categoryExists > 0)
                    {
                        string query = "INSERT INTO Product (P_Id, P_name, P_price, P_qun, P_cate) VALUES (@Pid, @Pname, @Pprice, @Pquantity, @Pcategory)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Pid", productId);
                        cmd.Parameters.AddWithValue("@Pname", productName);
                        cmd.Parameters.AddWithValue("@Pprice", productPrice);
                        cmd.Parameters.AddWithValue("@Pquantity", productQuantity);
                        cmd.Parameters.AddWithValue("@Pcategory", productCategory);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Product added successfully!");
                        LoadProducts();
                    }
                    else
                    {
                        MessageBox.Show("The selected category does not exist. Please enter a valid category.");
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
            int productId = int.Parse(ProductIdTextBox.Text);

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30"))
                {
                    conn.Open();
                    string query = "DELETE FROM Product WHERE P_Id = @Pid";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Pid", productId);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Product deleted successfully!");
                        LoadProducts();
                    }
                    else
                    {
                        MessageBox.Show("Product ID not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        private void dataGridViewManageProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadProducts();
        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {
            string searchValue = SearchproductTextBox4.Text.ToLower();

            if (productTable != null) // Ensure productTable is not null
            {
                DataView dv = new DataView(productTable);
                dv.RowFilter = $"[P_name] LIKE '%{searchValue}%'";
                // Update the DataGridView to show filtered results
                A.DataSource = dv;
            }
        }
    }
}
