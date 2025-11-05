using System;

using System.Data;

using System.Data.SqlClient; // For SQL operations

using System.Drawing;

using System.Windows.Forms;

namespace supershop

{

    public partial class ViewSellsForm : Form

    {

        // Connection string for your database

        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\Super Shop (7;32)\Super Shop (2.5)\Super Shop (2.5)\Super Shop\UserInfo.mdf"";Integrated Security=True;Connect Timeout=30";

        public ViewSellsForm()

        {

            InitializeComponent();

            LoadOrderData(); // Load the Order table data when the form is initialized

        }

        private void label_exit_Click(object sender, EventArgs e)

        {

            // Exit the application when the label is clicked

            Application.Exit();

        }

        private void label_exit_MouseEnter(object sender, EventArgs e)

        {

            // Change the color of the exit label when mouse enters

            label_exit.ForeColor = Color.Crimson;

        }

        private void label_exit_MouseLeave(object sender, EventArgs e)

        {

            // Change the color back when the mouse leaves

            label_exit.ForeColor = Color.SeaGreen;

        }

        private void ImageBackButton_Click(object sender, EventArgs e)

        {

            // Hide the current form and show the Admin Dashboard form

            this.Hide();

            AdminDash admindashform = new AdminDash();

            admindashform.Show();

        }

        // Method to load the order data from the Order table in the UserInfo database

        private void LoadOrderData(string filter = "")

        {

            using (SqlConnection conn = new SqlConnection(connectionString))

            {

                try

                {

                    conn.Open(); // Open the database connection

                    // SQL query to retrieve Id, ProductName, Quantity, and TotalPrice from the Order table

                    string query = "SELECT Id, ProductName, Quantity, TotalPrice FROM [Order]";

                    // Apply filtering if there's any text in guna2TextBox4

                    if (!string.IsNullOrEmpty(filter))

                    {

                        query += " WHERE ProductName LIKE @ProductName";

                    }

                    // SqlDataAdapter to execute the query and fill the DataTable

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);

                    // Add parameter if filtering is applied

                    if (!string.IsNullOrEmpty(filter))

                    {

                        dataAdapter.SelectCommand.Parameters.AddWithValue("@ProductName", "%" + filter + "%");

                    }

                    DataTable dataTable = new DataTable();

                    dataAdapter.Fill(dataTable); // Fill the DataTable with data from the query

                    // Bind the data to the DataGridView to display it

                    dataGridViewProduct.DataSource = dataTable;

                }

                catch (Exception ex)

                {

                    // Show an error message if something goes wrong

                    MessageBox.Show("An error occurred while loading order data: " + ex.Message);

                }

                finally

                {

                    // Ensure the connection is closed even if an error occurs

                    if (conn.State == ConnectionState.Open)

                    {

                        conn.Close();

                    }

                }

            }

        }

        // Event handler for when the text in guna2TextBox4 changes (used for searching/filtering)

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)

        {

            // Get the current text from the text box and filter the data

            string searchText = guna2TextBox4.Text.Trim();

            LoadOrderData(searchText); // Load the data with a filter applied based on the search text

        }

        private void dataGridViewProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}

