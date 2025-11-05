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
    public partial class SellerProfileForm : Form
    {
        public SellerProfileForm()
        {
            InitializeComponent();
        }

        private void ImageBackButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SellerDash sellerdash = new SellerDash();
            sellerdash.Show();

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

        private void UpdateButton_Click(object sender, EventArgs e)
        {

        }
    }
}
