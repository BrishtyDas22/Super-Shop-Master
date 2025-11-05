
namespace supershop
{
    partial class ManageCategoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageCategoryForm));
            this.label_exit = new System.Windows.Forms.Label();
            this.ImageBackButton = new Guna.UI2.WinForms.Guna2ImageButton();
            this.label3 = new System.Windows.Forms.Label();
            this.CatIdTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.CtNameTextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CTdesTextBox2 = new Guna.UI2.WinForms.Guna2TextBox();
            this.AddButton = new Guna.UI2.WinForms.Guna2Button();
            this.UpdateButton = new Guna.UI2.WinForms.Guna2Button();
            this.DeleteButton = new Guna.UI2.WinForms.Guna2Button();
            this.LogOut_PictureBox_Button = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridViewManageCategory = new System.Windows.Forms.DataGridView();
            this.Button_Manage_Category = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.LogOut_PictureBox_Button)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManageCategory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label_exit
            // 
            this.label_exit.AutoSize = true;
            this.label_exit.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_exit.ForeColor = System.Drawing.Color.SeaGreen;
            this.label_exit.Location = new System.Drawing.Point(924, 17);
            this.label_exit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_exit.Name = "label_exit";
            this.label_exit.Size = new System.Drawing.Size(45, 41);
            this.label_exit.TabIndex = 64;
            this.label_exit.Text = "X";
            this.label_exit.Click += new System.EventHandler(this.label_exit_Click);
            this.label_exit.MouseEnter += new System.EventHandler(this.label_exit_MouseEnter);
            this.label_exit.MouseLeave += new System.EventHandler(this.label_exit_MouseLeave);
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
            this.ImageBackButton.Location = new System.Drawing.Point(9, 12);
            this.ImageBackButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ImageBackButton.Name = "ImageBackButton";
            this.ImageBackButton.PressedState.ImageSize = new System.Drawing.Size(40, 40);
            this.ImageBackButton.Size = new System.Drawing.Size(70, 65);
            this.ImageBackButton.TabIndex = 65;
            this.ImageBackButton.UseTransparentBackground = true;
            this.ImageBackButton.Click += new System.EventHandler(this.ImageBackButton_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Crimson;
            this.label3.Location = new System.Drawing.Point(9, 178);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 45);
            this.label3.TabIndex = 66;
            this.label3.Text = "ID              :";
            // 
            // CatIdTextBox
            // 
            this.CatIdTextBox.BorderColor = System.Drawing.Color.Crimson;
            this.CatIdTextBox.BorderRadius = 15;
            this.CatIdTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.CatIdTextBox.DefaultText = "";
            this.CatIdTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.CatIdTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.CatIdTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CatIdTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CatIdTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CatIdTextBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CatIdTextBox.ForeColor = System.Drawing.Color.Black;
            this.CatIdTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CatIdTextBox.Location = new System.Drawing.Point(201, 182);
            this.CatIdTextBox.Margin = new System.Windows.Forms.Padding(6);
            this.CatIdTextBox.Name = "CatIdTextBox";
            this.CatIdTextBox.PasswordChar = '\0';
            this.CatIdTextBox.PlaceholderText = "";
            this.CatIdTextBox.SelectedText = "";
            this.CatIdTextBox.Size = new System.Drawing.Size(244, 43);
            this.CatIdTextBox.TabIndex = 67;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Location = new System.Drawing.Point(8, 255);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 45);
            this.label1.TabIndex = 68;
            this.label1.Text = "Name        :";
            // 
            // CtNameTextBox1
            // 
            this.CtNameTextBox1.BorderColor = System.Drawing.Color.Crimson;
            this.CtNameTextBox1.BorderRadius = 15;
            this.CtNameTextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.CtNameTextBox1.DefaultText = "";
            this.CtNameTextBox1.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.CtNameTextBox1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.CtNameTextBox1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CtNameTextBox1.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CtNameTextBox1.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CtNameTextBox1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CtNameTextBox1.ForeColor = System.Drawing.Color.Black;
            this.CtNameTextBox1.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CtNameTextBox1.Location = new System.Drawing.Point(201, 255);
            this.CtNameTextBox1.Margin = new System.Windows.Forms.Padding(6);
            this.CtNameTextBox1.Name = "CtNameTextBox1";
            this.CtNameTextBox1.PasswordChar = '\0';
            this.CtNameTextBox1.PlaceholderText = "";
            this.CtNameTextBox1.SelectedText = "";
            this.CtNameTextBox1.Size = new System.Drawing.Size(244, 43);
            this.CtNameTextBox1.TabIndex = 69;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.label2.Location = new System.Drawing.Point(2, 328);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(199, 45);
            this.label2.TabIndex = 70;
            this.label2.Text = "Description :";
            // 
            // CTdesTextBox2
            // 
            this.CTdesTextBox2.BorderColor = System.Drawing.Color.Crimson;
            this.CTdesTextBox2.BorderRadius = 15;
            this.CTdesTextBox2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.CTdesTextBox2.DefaultText = "";
            this.CTdesTextBox2.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.CTdesTextBox2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.CTdesTextBox2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CTdesTextBox2.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CTdesTextBox2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CTdesTextBox2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CTdesTextBox2.ForeColor = System.Drawing.Color.Black;
            this.CTdesTextBox2.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CTdesTextBox2.Location = new System.Drawing.Point(201, 331);
            this.CTdesTextBox2.Margin = new System.Windows.Forms.Padding(6);
            this.CTdesTextBox2.Name = "CTdesTextBox2";
            this.CTdesTextBox2.PasswordChar = '\0';
            this.CTdesTextBox2.PlaceholderText = "";
            this.CTdesTextBox2.SelectedText = "";
            this.CTdesTextBox2.Size = new System.Drawing.Size(244, 43);
            this.CTdesTextBox2.TabIndex = 71;
            // 
            // AddButton
            // 
            this.AddButton.BorderRadius = 20;
            this.AddButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddButton.FillColor = System.Drawing.Color.Crimson;
            this.AddButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButton.ForeColor = System.Drawing.Color.White;
            this.AddButton.Location = new System.Drawing.Point(18, 415);
            this.AddButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(99, 60);
            this.AddButton.TabIndex = 76;
            this.AddButton.Text = "Add";
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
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
            this.UpdateButton.Location = new System.Drawing.Point(160, 415);
            this.UpdateButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(135, 60);
            this.UpdateButton.TabIndex = 77;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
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
            this.DeleteButton.Location = new System.Drawing.Point(315, 415);
            this.DeleteButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(130, 60);
            this.DeleteButton.TabIndex = 78;
            this.DeleteButton.Text = "Delete";
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // LogOut_PictureBox_Button
            // 
            this.LogOut_PictureBox_Button.Image = ((System.Drawing.Image)(resources.GetObject("LogOut_PictureBox_Button.Image")));
            this.LogOut_PictureBox_Button.ImageRotate = 0F;
            this.LogOut_PictureBox_Button.Location = new System.Drawing.Point(910, 552);
            this.LogOut_PictureBox_Button.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.LogOut_PictureBox_Button.Name = "LogOut_PictureBox_Button";
            this.LogOut_PictureBox_Button.Size = new System.Drawing.Size(56, 52);
            this.LogOut_PictureBox_Button.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.LogOut_PictureBox_Button.TabIndex = 79;
            this.LogOut_PictureBox_Button.TabStop = false;
            this.LogOut_PictureBox_Button.Click += new System.EventHandler(this.LogOut_PictureBox_Button_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Crimson;
            this.label6.Location = new System.Drawing.Point(837, 568);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 23);
            this.label6.TabIndex = 80;
            this.label6.Text = "Log out";
            // 
            // dataGridViewManageCategory
            // 
            this.dataGridViewManageCategory.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewManageCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewManageCategory.Location = new System.Drawing.Point(472, 128);
            this.dataGridViewManageCategory.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridViewManageCategory.Name = "dataGridViewManageCategory";
            this.dataGridViewManageCategory.RowHeadersWidth = 62;
            this.dataGridViewManageCategory.Size = new System.Drawing.Size(494, 415);
            this.dataGridViewManageCategory.TabIndex = 83;
            this.dataGridViewManageCategory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewManageCategory_CellContentClick);
            // 
            // Button_Manage_Category
            // 
            this.Button_Manage_Category.BorderRadius = 20;
            this.Button_Manage_Category.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Button_Manage_Category.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Button_Manage_Category.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Button_Manage_Category.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Button_Manage_Category.FillColor = System.Drawing.Color.Crimson;
            this.Button_Manage_Category.FocusedColor = System.Drawing.Color.Crimson;
            this.Button_Manage_Category.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Manage_Category.ForeColor = System.Drawing.Color.White;
            this.Button_Manage_Category.Location = new System.Drawing.Point(88, 12);
            this.Button_Manage_Category.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Button_Manage_Category.Name = "Button_Manage_Category";
            this.Button_Manage_Category.PressedColor = System.Drawing.Color.Crimson;
            this.Button_Manage_Category.Size = new System.Drawing.Size(818, 45);
            this.Button_Manage_Category.TabIndex = 84;
            this.Button_Manage_Category.Text = "Manage Categories";
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox2.Image")));
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(315, 12);
            this.guna2PictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(54, 45);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox2.TabIndex = 85;
            this.guna2PictureBox2.TabStop = false;
            this.guna2PictureBox2.UseTransparentBackground = true;
            // 
            // ManageCategoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 615);
            this.Controls.Add(this.guna2PictureBox2);
            this.Controls.Add(this.Button_Manage_Category);
            this.Controls.Add(this.dataGridViewManageCategory);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.LogOut_PictureBox_Button);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.CTdesTextBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CtNameTextBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CatIdTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ImageBackButton);
            this.Controls.Add(this.label_exit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ManageCategoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManageCategoryForm";
            this.Load += new System.EventHandler(this.ManageCategoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.LogOut_PictureBox_Button)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManageCategory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_exit;
        private Guna.UI2.WinForms.Guna2ImageButton ImageBackButton;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox CatIdTextBox;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox CtNameTextBox1;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox CTdesTextBox2;
        private Guna.UI2.WinForms.Guna2Button AddButton;
        private Guna.UI2.WinForms.Guna2Button UpdateButton;
        private Guna.UI2.WinForms.Guna2Button DeleteButton;
        private Guna.UI2.WinForms.Guna2PictureBox LogOut_PictureBox_Button;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridViewManageCategory;
        private Guna.UI2.WinForms.Guna2Button Button_Manage_Category;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
    }
}