using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace supershop
{

    public partial class CustomerDashForm : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Super Shop (7;32)\\Super Shop (2.5)\\Super Shop (2.5)\\Super Shop\\UserInfo.mdf\";Integrated Security=True;Connect Timeout=30";
        private decimal totalPrice = 0;

        public CustomerDashForm()
        {
            InitializeComponent();
        }

        private void CustomerDashForm_Load(object sender, EventArgs e)
        {
            CustomerNameLabel.Text = Session.Username;
            CenterLabel();

            LoadCategories(); // Load categories when the form loads
        }

        private void CenterLabel()
        {
            CustomerNameLabel.Left = (panel1.Width - CustomerNameLabel.Width) / 2;
            CustomerNameLabel.Top = (panel1.Height - CustomerNameLabel.Height) / 2;
        }

        private void LoadCategories()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SELECT Ct_name FROM Categories", connection);
                SqlDataReader reader = command.ExecuteReader();

                CategoryComboBox.Items.Clear();
                while (reader.Read())
                {
                    CategoryComboBox.Items.Add(reader["Ct_name"].ToString());
                }
            }
        }

        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCategory = CategoryComboBox.SelectedItem.ToString();
            LoadProductsByCategory(selectedCategory);
        }

        private void LoadProductsByCategory(string category)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SELECT * FROM Product WHERE P_cate = @P_cate", connection);
                command.Parameters.AddWithValue("@P_cate", category);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView_Customer.DataSource = dataTable; 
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

        private void AddToCartButton_Click(object sender, EventArgs e)

        {    

            if (dataGridView_Customer.SelectedRows.Count > 0)
            {
                // Get the selected product's price
                decimal productPrice = Convert.ToDecimal(dataGridView_Customer.SelectedRows[0].Cells["P_price"].Value);
              
                // Get the entered quantity
                if (int.TryParse(QuantityTextBox.Text, out int quantity) && quantity > 0)
                {
                    // Calculate the total price for this product
                    decimal currentTotalPrice = productPrice * quantity;

                    // Increment the running total price
                    totalPrice += currentTotalPrice;

                    // Display the running total price in label4
                    label4.Text = $"TK: {totalPrice:C}";
                }
                else
                {
                    MessageBox.Show("Please enter a valid quantity.");
                }
            }
            else
            {
                MessageBox.Show("Please select a product.");
            }
        }

        private void PlaceOrderButton_Click(object sender, EventArgs e)
        {
            if (dataGridView_Customer.SelectedRows.Count > 0)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (DataGridViewRow row in dataGridView_Customer.SelectedRows)
                    {
                        // Get the selected product's name and price
                        string productName = row.Cells["P_name"].Value.ToString();
                        decimal productPrice = Convert.ToDecimal(row.Cells["P_price"].Value);

                        // Get the entered quantity
                        if (int.TryParse(QuantityTextBox.Text, out int quantity) && quantity > 0)
                        {
                            // Calculate the total price for this product
                            decimal currentTotalPrice = productPrice * quantity;

                            // Insert the order details into the Order table
                            string query = "INSERT INTO [Order] (ProductName, Quantity, TotalPrice) VALUES (@ProductName, @Quantity, @TotalPrice)";
                            SqlCommand command = new SqlCommand(query, connection);
                            command.Parameters.AddWithValue("@ProductName", productName);
                            command.Parameters.AddWithValue("@Quantity", quantity);
                            command.Parameters.AddWithValue("@TotalPrice", currentTotalPrice);
                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Order placed successfully!");

                    // Clear cart total
                    totalPrice = 0;
                    label4.Text = $"TK: {totalPrice:C}";

                    // Load the orders into dataGridView1
                    LoadOrders();
                }
            }
            else
            {
                MessageBox.Show("Please select a product.");
            }
        }

        private void LoadOrders()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SELECT * FROM [Order]", connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
        }


        private void AddToCartButton_MouseEnter(object sender, EventArgs e)
        {
            AddToCartButton.FillColor = Color.SeaGreen;
        }

        private void AddToCartButton_MouseLeave(object sender, EventArgs e)
        {
            AddToCartButton.FillColor = Color.Crimson;
        }

        private void PlaceOrderButton_MouseEnter(object sender, EventArgs e)
        {
            PlaceOrderButton.FillColor = Color.SeaGreen;
        }

        private void PlaceOrderButton_MouseLeave(object sender, EventArgs e)
        {
            PlaceOrderButton.FillColor = Color.Crimson;
        }

        private void CustomerProfileButton_Click(object sender, EventArgs e)
        {
            CustomerProfileForm form = new CustomerProfileForm();
            form.Show();
        }

        private void dataGridView_Customer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell content click if needed
        }

        private void QuantityTextBox_TextChanged(object sender, EventArgs e)
        {
            // Handle quantity text change if needed
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell content click if needed
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
