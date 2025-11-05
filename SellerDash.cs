using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace supershop
{
    public partial class SellerDash : Form
    {
        public SellerDash()
        {
            InitializeComponent();
        }

       
       
        private void label_exit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label_exit_MouseEnter(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.Crimson;
        }

        private void label_exit_MouseLeave(object sender, EventArgs e)
        {
            label_exit.ForeColor = Color.SeaGreen;
        }

        private void LogOut_PictureBox_Button_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignForm sform = new SignForm();
            sform.Show();
        }

        private void Button_Manage_Product_Click(object sender, EventArgs e)
        {
            ManageProductsForm manageProduct = new ManageProductsForm();
            manageProduct.Show();
            this.Hide();
        }

        private void Button_Manage_Categories_Click(object sender, EventArgs e)
        {
            ManageCategoryForm manageCategory = new ManageCategoryForm();
            manageCategory.Show();
            this.Hide();
        }

        private void Button_Manage_Product_MouseEnter(object sender, EventArgs e)
        {
            Button_Manage_Product.FillColor = Color.SeaGreen;
        }

        private void Button_Manage_Product_MouseLeave(object sender, EventArgs e)
        {
            Button_Manage_Product.FillColor = Color.Crimson;
        }

        private void Button_Manage_Categories_MouseEnter(object sender, EventArgs e)
        {
            Button_Manage_Categories.FillColor = Color.SeaGreen;
        }

        private void Button_Manage_Categories_MouseLeave(object sender, EventArgs e)
        {
            Button_Manage_Categories.FillColor = Color.Crimson;
        }

        private void Button_View_Selling_Click(object sender, EventArgs e)
        {
            ViewSellsForm viewseels = new ViewSellsForm();
            viewseels.Show();


        }
    }
}
