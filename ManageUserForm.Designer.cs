
namespace supershop
{
    partial class ManageUserForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageUserForm));
            this.ImageBackButton = new Guna.UI2.WinForms.Guna2ImageButton();
            this.label_exit = new System.Windows.Forms.Label();
            this.dataGridViewManageProduct = new System.Windows.Forms.DataGridView();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.Button_Manage_User = new Guna.UI2.WinForms.Guna2Button();
            this.DeleteButton = new Guna.UI2.WinForms.Guna2Button();
            this.UpdateButton = new Guna.UI2.WinForms.Guna2Button();
            this.label6 = new System.Windows.Forms.Label();
            this.LogOut_PictureBox_Button = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.SearchUserTextBox4 = new Guna.UI2.WinForms.Guna2TextBox();
            this.refreshLogoPictureBox = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManageProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LogOut_PictureBox_Button)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshLogoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // ImageBackButton
            // 
            this.ImageBackButton.BackColor = System.Drawing.Color.Transparent;
            this.ImageBackButton.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.ImageBackButton.HoverState.ImageSize = new System.Drawing.Size(40, 40);
            this.ImageBackButton.Image = ((System.Drawing.Image)(resources.GetObject("ImageBackButton.Image")));
            this.ImageBackButton.ImageOffset = new System.Drawing.Point(0, 0);
            this.ImageBackButton.ImageRotate = 0F;
            this.ImageBackButton.ImageSize = new System.Drawing.Size(40, 40);
            this.ImageBackButton.Location = new System.Drawing.Point(0, 1);
            this.ImageBackButton.Name = "ImageBackButton";
            this.ImageBackButton.PressedState.ImageSize = new System.Drawing.Size(40, 40);
            this.ImageBackButton.Size = new System.Drawing.Size(47, 42);
            this.ImageBackButton.TabIndex = 48;
            this.ImageBackButton.UseTransparentBackground = true;
            this.ImageBackButton.Click += new System.EventHandler(this.ImageBackButton_Click_1);
            // 
            // label_exit
            // 
            this.label_exit.AutoSize = true;
            this.label_exit.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_exit.ForeColor = System.Drawing.Color.SeaGreen;
            this.label_exit.Location = new System.Drawing.Point(619, 1);
            this.label_exit.Name = "label_exit";
            this.label_exit.Size = new System.Drawing.Size(28, 26);
            this.label_exit.TabIndex = 36;
            this.label_exit.Text = "X";
            this.label_exit.Click += new System.EventHandler(this.label_exit_Click_1);
            // 
            // dataGridViewManageProduct
            // 
            this.dataGridViewManageProduct.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewManageProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewManageProduct.Location = new System.Drawing.Point(288, 83);
            this.dataGridViewManageProduct.Name = "dataGridViewManageProduct";
            this.dataGridViewManageProduct.RowHeadersWidth = 62;
            this.dataGridViewManageProduct.Size = new System.Drawing.Size(311, 270);
            this.dataGridViewManageProduct.TabIndex = 84;
            this.dataGridViewManageProduct.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewManageProduct_CellContentClick);
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox2.Image")));
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(204, 1);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(36, 29);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox2.TabIndex = 87;
            this.guna2PictureBox2.TabStop = false;
            this.guna2PictureBox2.UseTransparentBackground = true;
            // 
            // Button_Manage_User
            // 
            this.Button_Manage_User.BorderRadius = 20;
            this.Button_Manage_User.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Button_Manage_User.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Button_Manage_User.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Button_Manage_User.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Button_Manage_User.FillColor = System.Drawing.Color.Crimson;
            this.Button_Manage_User.FocusedColor = System.Drawing.Color.Crimson;
            this.Button_Manage_User.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Manage_User.ForeColor = System.Drawing.Color.White;
            this.Button_Manage_User.Location = new System.Drawing.Point(53, 1);
            this.Button_Manage_User.Name = "Button_Manage_User";
            this.Button_Manage_User.PressedColor = System.Drawing.Color.Crimson;
            this.Button_Manage_User.Size = new System.Drawing.Size(545, 29);
            this.Button_Manage_User.TabIndex = 86;
            this.Button_Manage_User.Text = "Manage Users";
            this.Button_Manage_User.Click += new System.EventHandler(this.Button_Manage_User_Click);
            // 
            // DeleteButton
            // 
            this.DeleteButton.BorderRadius = 20;
            this.DeleteButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.DeleteButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.DeleteButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.DeleteButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.DeleteButton.FillColor = System.Drawing.Color.Crimson;
            this.DeleteButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteButton.ForeColor = System.Drawing.Color.White;
            this.DeleteButton.Location = new System.Drawing.Point(174, 183);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(87, 39);
            this.DeleteButton.TabIndex = 90;
            this.DeleteButton.Text = "Delete";
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.BorderRadius = 20;
            this.UpdateButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.UpdateButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.UpdateButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.UpdateButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.UpdateButton.FillColor = System.Drawing.Color.Crimson;
            this.UpdateButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateButton.ForeColor = System.Drawing.Color.White;
            this.UpdateButton.Location = new System.Drawing.Point(53, 183);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(81, 39);
            this.UpdateButton.TabIndex = 89;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Crimson;
            this.label6.Location = new System.Drawing.Point(552, 373);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 13);
            this.label6.TabIndex = 92;
            this.label6.Text = "Log out";
            // 
            // LogOut_PictureBox_Button
            // 
            this.LogOut_PictureBox_Button.Image = ((System.Drawing.Image)(resources.GetObject("LogOut_PictureBox_Button.Image")));
            this.LogOut_PictureBox_Button.ImageRotate = 0F;
            this.LogOut_PictureBox_Button.Location = new System.Drawing.Point(601, 363);
            this.LogOut_PictureBox_Button.Name = "LogOut_PictureBox_Button";
            this.LogOut_PictureBox_Button.Size = new System.Drawing.Size(37, 34);
            this.LogOut_PictureBox_Button.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.LogOut_PictureBox_Button.TabIndex = 91;
            this.LogOut_PictureBox_Button.TabStop = false;
            this.LogOut_PictureBox_Button.Click += new System.EventHandler(this.LogOut_PictureBox_Button_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Crimson;
            this.label7.Location = new System.Drawing.Point(305, 44);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 30);
            this.label7.TabIndex = 99;
            this.label7.Text = "Search   :";
            // 
            // SearchUserTextBox4
            // 
            this.SearchUserTextBox4.BorderColor = System.Drawing.Color.Crimson;
            this.SearchUserTextBox4.BorderRadius = 19;
            this.SearchUserTextBox4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.SearchUserTextBox4.DefaultText = "";
            this.SearchUserTextBox4.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.SearchUserTextBox4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.SearchUserTextBox4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SearchUserTextBox4.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SearchUserTextBox4.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SearchUserTextBox4.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.SearchUserTextBox4.ForeColor = System.Drawing.Color.Black;
            this.SearchUserTextBox4.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SearchUserTextBox4.Location = new System.Drawing.Point(412, 49);
            this.SearchUserTextBox4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.SearchUserTextBox4.Name = "SearchUserTextBox4";
            this.SearchUserTextBox4.PasswordChar = '\0';
            this.SearchUserTextBox4.PlaceholderText = "";
            this.SearchUserTextBox4.SelectedText = "";
            this.SearchUserTextBox4.Size = new System.Drawing.Size(122, 24);
            this.SearchUserTextBox4.TabIndex = 98;
            this.SearchUserTextBox4.TextChanged += new System.EventHandler(this.SearchUserTextBox4_TextChanged_1);
            // 
            // refreshLogoPictureBox
            // 
            this.refreshLogoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.refreshLogoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("refreshLogoPictureBox.Image")));
            this.refreshLogoPictureBox.ImageRotate = 0F;
            this.refreshLogoPictureBox.Location = new System.Drawing.Point(555, 45);
            this.refreshLogoPictureBox.Name = "refreshLogoPictureBox";
            this.refreshLogoPictureBox.Size = new System.Drawing.Size(30, 32);
            this.refreshLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.refreshLogoPictureBox.TabIndex = 97;
            this.refreshLogoPictureBox.TabStop = false;
            this.refreshLogoPictureBox.UseTransparentBackground = true;
            // 
            // ManageUserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 400);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.SearchUserTextBox4);
            this.Controls.Add(this.refreshLogoPictureBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.LogOut_PictureBox_Button);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.guna2PictureBox2);
            this.Controls.Add(this.Button_Manage_User);
            this.Controls.Add(this.dataGridViewManageProduct);
            this.Controls.Add(this.ImageBackButton);
            this.Controls.Add(this.label_exit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ManageUserForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManageUserForm";
            this.Load += new System.EventHandler(this.ManageUserForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManageProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LogOut_PictureBox_Button)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshLogoPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ImageButton ImageBackButton;
        private System.Windows.Forms.Label label_exit;
        private System.Windows.Forms.DataGridView dataGridViewManageProduct;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private Guna.UI2.WinForms.Guna2Button Button_Manage_User;
        private Guna.UI2.WinForms.Guna2Button DeleteButton;
        private Guna.UI2.WinForms.Guna2Button UpdateButton;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2PictureBox LogOut_PictureBox_Button;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2TextBox SearchUserTextBox4;
        private Guna.UI2.WinForms.Guna2PictureBox refreshLogoPictureBox;
    }
}