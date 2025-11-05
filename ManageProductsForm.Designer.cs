
namespace supershop
{
    partial class ManageProductsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageProductsForm));
            this.label_exit = new System.Windows.Forms.Label();
            this.ImageBackButton = new Guna.UI2.WinForms.Guna2ImageButton();
            this.label3 = new System.Windows.Forms.Label();
            this.ProductIdTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.UsernameTextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.PriceTextBox2 = new Guna.UI2.WinForms.Guna2TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.QuanTextBox3 = new Guna.UI2.WinForms.Guna2TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.CategoryComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.AddButton = new Guna.UI2.WinForms.Guna2Button();
            this.UpdateButton = new Guna.UI2.WinForms.Guna2Button();
            this.DeleteButton = new Guna.UI2.WinForms.Guna2Button();
            this.LogOut_PictureBox_Button = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.refreshLogoPictureBox = new Guna.UI2.WinForms.Guna2PictureBox();
            this.A = new System.Windows.Forms.DataGridView();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.Button_Manage_Product = new Guna.UI2.WinForms.Guna2Button();
            this.SearchproductTextBox4 = new Guna.UI2.WinForms.Guna2TextBox();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.LogOut_PictureBox_Button)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshLogoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label_exit
            // 
            this.label_exit.AutoSize = true;
            this.label_exit.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_exit.ForeColor = System.Drawing.Color.SeaGreen;
            this.label_exit.Location = new System.Drawing.Point(915, 14);
            this.label_exit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_exit.Name = "label_exit";
            this.label_exit.Size = new System.Drawing.Size(45, 41);
            this.label_exit.TabIndex = 40;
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
            this.ImageBackButton.Location = new System.Drawing.Point(0, 9);
            this.ImageBackButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ImageBackButton.Name = "ImageBackButton";
            this.ImageBackButton.PressedState.ImageSize = new System.Drawing.Size(40, 40);
            this.ImageBackButton.Size = new System.Drawing.Size(70, 65);
            this.ImageBackButton.TabIndex = 41;
            this.ImageBackButton.UseTransparentBackground = true;
            this.ImageBackButton.Click += new System.EventHandler(this.ImageBackButton_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Crimson;
            this.label3.Location = new System.Drawing.Point(10, 160);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(177, 45);
            this.label3.TabIndex = 43;
            this.label3.Text = "ID             :";
            // 
            // ProductIdTextBox
            // 
            this.ProductIdTextBox.BorderColor = System.Drawing.Color.Crimson;
            this.ProductIdTextBox.BorderRadius = 15;
            this.ProductIdTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ProductIdTextBox.DefaultText = "";
            this.ProductIdTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.ProductIdTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.ProductIdTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ProductIdTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ProductIdTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ProductIdTextBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ProductIdTextBox.ForeColor = System.Drawing.Color.Black;
            this.ProductIdTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ProductIdTextBox.Location = new System.Drawing.Point(192, 166);
            this.ProductIdTextBox.Margin = new System.Windows.Forms.Padding(6);
            this.ProductIdTextBox.Name = "ProductIdTextBox";
            this.ProductIdTextBox.PasswordChar = '\0';
            this.ProductIdTextBox.PlaceholderText = "";
            this.ProductIdTextBox.SelectedText = "";
            this.ProductIdTextBox.Size = new System.Drawing.Size(244, 43);
            this.ProductIdTextBox.TabIndex = 44;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Location = new System.Drawing.Point(10, 220);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 45);
            this.label1.TabIndex = 45;
            this.label1.Text = "Name       :";
            // 
            // UsernameTextBox1
            // 
            this.UsernameTextBox1.BorderColor = System.Drawing.Color.Crimson;
            this.UsernameTextBox1.BorderRadius = 15;
            this.UsernameTextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.UsernameTextBox1.DefaultText = "";
            this.UsernameTextBox1.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.UsernameTextBox1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.UsernameTextBox1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.UsernameTextBox1.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.UsernameTextBox1.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.UsernameTextBox1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.UsernameTextBox1.ForeColor = System.Drawing.Color.Black;
            this.UsernameTextBox1.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.UsernameTextBox1.Location = new System.Drawing.Point(192, 223);
            this.UsernameTextBox1.Margin = new System.Windows.Forms.Padding(6);
            this.UsernameTextBox1.Name = "UsernameTextBox1";
            this.UsernameTextBox1.PasswordChar = '\0';
            this.UsernameTextBox1.PlaceholderText = "";
            this.UsernameTextBox1.SelectedText = "";
            this.UsernameTextBox1.Size = new System.Drawing.Size(244, 43);
            this.UsernameTextBox1.TabIndex = 46;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.label2.Location = new System.Drawing.Point(10, 275);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 45);
            this.label2.TabIndex = 47;
            this.label2.Text = "Price        :";
            // 
            // PriceTextBox2
            // 
            this.PriceTextBox2.BorderColor = System.Drawing.Color.Crimson;
            this.PriceTextBox2.BorderRadius = 15;
            this.PriceTextBox2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PriceTextBox2.DefaultText = "";
            this.PriceTextBox2.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.PriceTextBox2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.PriceTextBox2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PriceTextBox2.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PriceTextBox2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.PriceTextBox2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.PriceTextBox2.ForeColor = System.Drawing.Color.Black;
            this.PriceTextBox2.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.PriceTextBox2.Location = new System.Drawing.Point(192, 278);
            this.PriceTextBox2.Margin = new System.Windows.Forms.Padding(6);
            this.PriceTextBox2.Name = "PriceTextBox2";
            this.PriceTextBox2.PasswordChar = '\0';
            this.PriceTextBox2.PlaceholderText = "";
            this.PriceTextBox2.SelectedText = "";
            this.PriceTextBox2.Size = new System.Drawing.Size(244, 43);
            this.PriceTextBox2.TabIndex = 48;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Crimson;
            this.label4.Location = new System.Drawing.Point(10, 332);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 45);
            this.label4.TabIndex = 49;
            this.label4.Text = "Quantity  :";
            // 
            // QuanTextBox3
            // 
            this.QuanTextBox3.BorderColor = System.Drawing.Color.Crimson;
            this.QuanTextBox3.BorderRadius = 15;
            this.QuanTextBox3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.QuanTextBox3.DefaultText = "";
            this.QuanTextBox3.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.QuanTextBox3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.QuanTextBox3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.QuanTextBox3.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.QuanTextBox3.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.QuanTextBox3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.QuanTextBox3.ForeColor = System.Drawing.Color.Black;
            this.QuanTextBox3.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.QuanTextBox3.Location = new System.Drawing.Point(192, 335);
            this.QuanTextBox3.Margin = new System.Windows.Forms.Padding(6);
            this.QuanTextBox3.Name = "QuanTextBox3";
            this.QuanTextBox3.PasswordChar = '\0';
            this.QuanTextBox3.PlaceholderText = "";
            this.QuanTextBox3.SelectedText = "";
            this.QuanTextBox3.Size = new System.Drawing.Size(244, 43);
            this.QuanTextBox3.TabIndex = 50;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Crimson;
            this.label5.Location = new System.Drawing.Point(10, 392);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 45);
            this.label5.TabIndex = 51;
            this.label5.Text = "Category :";
            // 
            // CategoryComboBox
            // 
            this.CategoryComboBox.AutoRoundedCorners = true;
            this.CategoryComboBox.BackColor = System.Drawing.Color.Transparent;
            this.CategoryComboBox.BorderColor = System.Drawing.Color.Crimson;
            this.CategoryComboBox.BorderRadius = 17;
            this.CategoryComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CategoryComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CategoryComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CategoryComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CategoryComboBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CategoryComboBox.ForeColor = System.Drawing.Color.Black;
            this.CategoryComboBox.ItemHeight = 30;
            this.CategoryComboBox.Items.AddRange(new object[] {
            "Meat",
            "Fruite",
            "Juice",
            "Water",
            "Bevarage"});
            this.CategoryComboBox.Location = new System.Drawing.Point(192, 392);
            this.CategoryComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CategoryComboBox.Name = "CategoryComboBox";
            this.CategoryComboBox.Size = new System.Drawing.Size(242, 36);
            this.CategoryComboBox.TabIndex = 52;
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
            this.AddButton.Location = new System.Drawing.Point(18, 480);
            this.AddButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(99, 60);
            this.AddButton.TabIndex = 53;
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
            this.UpdateButton.Location = new System.Drawing.Point(146, 480);
            this.UpdateButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(135, 60);
            this.UpdateButton.TabIndex = 54;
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
            this.DeleteButton.Location = new System.Drawing.Point(306, 480);
            this.DeleteButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(130, 60);
            this.DeleteButton.TabIndex = 55;
            this.DeleteButton.Text = "Delete";
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // LogOut_PictureBox_Button
            // 
            this.LogOut_PictureBox_Button.Image = ((System.Drawing.Image)(resources.GetObject("LogOut_PictureBox_Button.Image")));
            this.LogOut_PictureBox_Button.ImageRotate = 0F;
            this.LogOut_PictureBox_Button.Location = new System.Drawing.Point(902, 549);
            this.LogOut_PictureBox_Button.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.LogOut_PictureBox_Button.Name = "LogOut_PictureBox_Button";
            this.LogOut_PictureBox_Button.Size = new System.Drawing.Size(56, 52);
            this.LogOut_PictureBox_Button.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.LogOut_PictureBox_Button.TabIndex = 56;
            this.LogOut_PictureBox_Button.TabStop = false;
            this.LogOut_PictureBox_Button.Click += new System.EventHandler(this.LogOut_PictureBox_Button_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Crimson;
            this.label6.Location = new System.Drawing.Point(828, 565);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 23);
            this.label6.TabIndex = 57;
            this.label6.Text = "Log out";
            // 
            // refreshLogoPictureBox
            // 
            this.refreshLogoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.refreshLogoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("refreshLogoPictureBox.Image")));
            this.refreshLogoPictureBox.ImageRotate = 0F;
            this.refreshLogoPictureBox.Location = new System.Drawing.Point(883, 107);
            this.refreshLogoPictureBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.refreshLogoPictureBox.Name = "refreshLogoPictureBox";
            this.refreshLogoPictureBox.Size = new System.Drawing.Size(69, 55);
            this.refreshLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.refreshLogoPictureBox.TabIndex = 59;
            this.refreshLogoPictureBox.TabStop = false;
            this.refreshLogoPictureBox.UseTransparentBackground = true;
            // 
            // A
            // 
            this.A.BackgroundColor = System.Drawing.Color.White;
            this.A.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.A.Location = new System.Drawing.Point(480, 174);
            this.A.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.A.Name = "A";
            this.A.RowHeadersWidth = 62;
            this.A.Size = new System.Drawing.Size(477, 366);
            this.A.TabIndex = 60;
            this.A.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewManageProduct_CellContentClick);
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox2.Image")));
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(315, 9);
            this.guna2PictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(54, 45);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox2.TabIndex = 87;
            this.guna2PictureBox2.TabStop = false;
            this.guna2PictureBox2.UseTransparentBackground = true;
            // 
            // Button_Manage_Product
            // 
            this.Button_Manage_Product.BorderRadius = 20;
            this.Button_Manage_Product.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Button_Manage_Product.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Button_Manage_Product.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Button_Manage_Product.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Button_Manage_Product.FillColor = System.Drawing.Color.Crimson;
            this.Button_Manage_Product.FocusedColor = System.Drawing.Color.Crimson;
            this.Button_Manage_Product.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Manage_Product.ForeColor = System.Drawing.Color.White;
            this.Button_Manage_Product.Location = new System.Drawing.Point(88, 9);
            this.Button_Manage_Product.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Button_Manage_Product.Name = "Button_Manage_Product";
            this.Button_Manage_Product.PressedColor = System.Drawing.Color.Crimson;
            this.Button_Manage_Product.Size = new System.Drawing.Size(818, 45);
            this.Button_Manage_Product.TabIndex = 86;
            this.Button_Manage_Product.Text = "Manage Products";
            // 
            // SearchproductTextBox4
            // 
            this.SearchproductTextBox4.BorderColor = System.Drawing.Color.Crimson;
            this.SearchproductTextBox4.BorderRadius = 19;
            this.SearchproductTextBox4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.SearchproductTextBox4.DefaultText = "";
            this.SearchproductTextBox4.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.SearchproductTextBox4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.SearchproductTextBox4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SearchproductTextBox4.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SearchproductTextBox4.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SearchproductTextBox4.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.SearchproductTextBox4.ForeColor = System.Drawing.Color.Black;
            this.SearchproductTextBox4.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SearchproductTextBox4.Location = new System.Drawing.Point(682, 113);
            this.SearchproductTextBox4.Margin = new System.Windows.Forms.Padding(6);
            this.SearchproductTextBox4.Name = "SearchproductTextBox4";
            this.SearchproductTextBox4.PasswordChar = '\0';
            this.SearchproductTextBox4.PlaceholderText = "";
            this.SearchproductTextBox4.SelectedText = "";
            this.SearchproductTextBox4.Size = new System.Drawing.Size(207, 43);
            this.SearchproductTextBox4.TabIndex = 88;
            this.SearchproductTextBox4.TextChanged += new System.EventHandler(this.guna2TextBox4_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Crimson;
            this.label7.Location = new System.Drawing.Point(522, 111);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(150, 45);
            this.label7.TabIndex = 89;
            this.label7.Text = "Search   :";
            // 
            // ManageProductsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 615);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.SearchproductTextBox4);
            this.Controls.Add(this.guna2PictureBox2);
            this.Controls.Add(this.Button_Manage_Product);
            this.Controls.Add(this.A);
            this.Controls.Add(this.refreshLogoPictureBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.LogOut_PictureBox_Button);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.CategoryComboBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.QuanTextBox3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.PriceTextBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.UsernameTextBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ProductIdTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ImageBackButton);
            this.Controls.Add(this.label_exit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ManageProductsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManageProductsForm";
            ((System.ComponentModel.ISupportInitialize)(this.LogOut_PictureBox_Button)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshLogoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_exit;
        private Guna.UI2.WinForms.Guna2ImageButton ImageBackButton;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox ProductIdTextBox;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox UsernameTextBox1;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox PriceTextBox2;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox QuanTextBox3;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2ComboBox CategoryComboBox;
        private Guna.UI2.WinForms.Guna2Button AddButton;
        private Guna.UI2.WinForms.Guna2Button UpdateButton;
        private Guna.UI2.WinForms.Guna2Button DeleteButton;
        private Guna.UI2.WinForms.Guna2PictureBox LogOut_PictureBox_Button;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2PictureBox refreshLogoPictureBox;
        private System.Windows.Forms.DataGridView A;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private Guna.UI2.WinForms.Guna2Button Button_Manage_Product;
        private Guna.UI2.WinForms.Guna2TextBox SearchproductTextBox4;
        private System.Windows.Forms.Label label7;
    }
}