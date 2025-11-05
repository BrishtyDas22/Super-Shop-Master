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
    public partial class AdminDash : Form
    {
        public AdminDash()
        {
            InitializeComponent();
        }

        private void AdminDash_Load(object sender, EventArgs e)
        {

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

       

        private void Button_Manage_User_MouseEnter(object sender, EventArgs e)
        {
            Button_Manage_User.FillColor = Color.SeaGreen;
        }

        private void Button_Manage_User_MouseLeave(object sender, EventArgs e)
        {
            Button_Manage_User.FillColor = Color.Crimson;
        }

        private void Button_Manage_Selling_MouseEnter(object sender, EventArgs e)
        {
            Button_View_Sells.FillColor = Color.SeaGreen;
        }

        private void Button_Manage_Selling_MouseLeave(object sender, EventArgs e)
        {
            Button_View_Sells.FillColor = Color.Crimson;
        }

        private void Button_Manage_User_Click(object sender, EventArgs e)
        {
            ManageUserForm manageuser = new ManageUserForm();
            manageuser.Show();
            this.Hide();
        }

        private void ButtonViewProductAdmin_Click(object sender, EventArgs e)
        {
            ViewProductsForm viewproduct = new ViewProductsForm();
            viewproduct.Show();
            this.Hide();
        }

        private void ButtonViewProductAdmin_MouseEnter(object sender, EventArgs e)
        {
            ButtonViewProductAdmin.FillColor = Color.SeaGreen;
        }

        private void ButtonViewProductAdmin_MouseLeave(object sender, EventArgs e)
        {
            ButtonViewProductAdmin.FillColor = Color.Crimson;
        }

        private void Button_View_Sells_Click(object sender, EventArgs e)
        {
            ViewSellsForm viewsells = new ViewSellsForm();
            viewsells.Show();
            this.Hide();
        }
    }
}
