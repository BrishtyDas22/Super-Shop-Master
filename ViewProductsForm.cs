using System;
using System.Data;
using System.Data.SqlClient; // Adjust based on your database provider
using System.Drawing;
using System.Windows.Forms;

namespace supershop
{
    public partial class ViewProductsForm : Form
    {
        private DataTable productTable; // This will hold the product data

        public ViewProductsForm()
        {
            InitializeComponent();
            LoadProducts(); // Load products when the form is initialized
        }

        private void LoadProducts()
        {
            // Replace the connection string with your database connection details
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Product", connection);
                productTable = new DataTable();
                adapter.Fill(productTable); 

                // Bind the DataTable to the DataGridView
                dataGridViewProduct.DataSource = productTable;
            }
        }

        private void label_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ImageBackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDash admindashform = new AdminDash();
            admindashform.Show();
        }

        private void label_exit_MouseEnter(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.Crimson;
        }

        private void label_exit_MouseLeave(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.SeaGreen;
        }

        private void refreshLogoPictureBox_Click(object sender, EventArgs e)
        {
            LoadProducts(); 
        }

        private void Button_View_Product_Click(object sender, EventArgs e)
        {
            // Any additional view product logic can go here
        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {
            
            string searchValue = guna2TextBox4.Text.ToLower();

            
            DataView dv = new DataView(productTable);
            dv.RowFilter = $"[P_name] LIKE '%{searchValue}%'"; 
            // Update the DataGridView to show filtered results
            dataGridViewProduct.DataSource = dv;
        }

        private void dataGridViewProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell clicks if needed
        }

        private void ViewProductsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
