namespace BaiCuoiKy
{
    partial class frmLogin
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			txtUsername = new TextBox();
			txtPassword = new TextBox();
			btnLogin = new Button();
			btnExit = new Button();
			btnDangky = new Button();
			pictureBox1 = new PictureBox();
			NHOM8SHOP = new Label();
			label4 = new Label();
			panel1 = new Panel();
			pictureBox2 = new PictureBox();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(492, 35);
			label1.Name = "label1";
			label1.Size = new Size(166, 38);
			label1.TabIndex = 0;
			label1.Text = "Đăng Nhập";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.Location = new Point(349, 118);
			label2.Name = "label2";
			label2.Size = new Size(100, 28);
			label2.TabIndex = 1;
			label2.Text = "Tài Khoản:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.Location = new Point(349, 174);
			label3.Name = "label3";
			label3.Size = new Size(100, 28);
			label3.TabIndex = 2;
			label3.Text = "Mật Khẩu:";
			// 
			// txtUsername
			// 
			txtUsername.Location = new Point(455, 119);
			txtUsername.Name = "txtUsername";
			txtUsername.Size = new Size(223, 27);
			txtUsername.TabIndex = 3;
			// 
			// txtPassword
			// 
			txtPassword.Location = new Point(455, 175);
			txtPassword.Name = "txtPassword";
			txtPassword.Size = new Size(223, 27);
			txtPassword.TabIndex = 4;
			txtPassword.UseSystemPasswordChar = true;
			// 
			// btnLogin
			// 
			btnLogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnLogin.Location = new Point(378, 229);
			btnLogin.Name = "btnLogin";
			btnLogin.Size = new Size(125, 37);
			btnLogin.TabIndex = 5;
			btnLogin.Text = "Đăng nhập";
			btnLogin.UseVisualStyleBackColor = true;
			btnLogin.Click += btnLogin_Click;
			// 
			// btnExit
			// 
			btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnExit.Location = new Point(668, 229);
			btnExit.Name = "btnExit";
			btnExit.Size = new Size(125, 37);
			btnExit.TabIndex = 6;
			btnExit.Text = "Thoát";
			btnExit.UseVisualStyleBackColor = true;
			btnExit.Click += btnExit_Click;
			// 
			// btnDangky
			// 
			btnDangky.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnDangky.Location = new Point(516, 229);
			btnDangky.Name = "btnDangky";
			btnDangky.Size = new Size(125, 37);
			btnDangky.TabIndex = 7;
			btnDangky.Text = "Đăng ký";
			btnDangky.UseVisualStyleBackColor = true;
			btnDangky.Click += btnDangky_Click;
			// 
			// pictureBox1
			// 
			pictureBox1.BackColor = Color.White;
			pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
			pictureBox1.Location = new Point(59, 71);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(224, 224);
			pictureBox1.TabIndex = 2;
			pictureBox1.TabStop = false;
			// 
			// NHOM8SHOP
			// 
			NHOM8SHOP.AutoSize = true;
			NHOM8SHOP.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
			NHOM8SHOP.Location = new Point(71, 316);
			NHOM8SHOP.Name = "NHOM8SHOP";
			NHOM8SHOP.Size = new Size(196, 38);
			NHOM8SHOP.TabIndex = 1;
			NHOM8SHOP.Text = "NHOM8SHOP";
			NHOM8SHOP.Click += NHOM10SHOP_Click;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.Location = new Point(78, 272);
			label4.Name = "label4";
			label4.Size = new Size(142, 41);
			label4.TabIndex = 8;
			label4.Text = "NHÓM 8";
			// 
			// panel1
			// 
			panel1.BackColor = SystemColors.ActiveCaption;
			panel1.Controls.Add(pictureBox2);
			panel1.Controls.Add(label4);
			panel1.Location = new Point(2, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(304, 457);
			panel1.TabIndex = 9;
			// 
			// pictureBox2
			// 
			pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
			pictureBox2.Location = new Point(38, 50);
			pictureBox2.Name = "pictureBox2";
			pictureBox2.Size = new Size(227, 219);
			pictureBox2.TabIndex = 0;
			pictureBox2.TabStop = false;
			// 
			// frmLogin
			// 
			AcceptButton = btnLogin;
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 451);
			Controls.Add(panel1);
			Controls.Add(btnDangky);
			Controls.Add(btnExit);
			Controls.Add(btnLogin);
			Controls.Add(txtPassword);
			Controls.Add(txtUsername);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "frmLogin";
			Text = "frmLogin";
			WindowState = FormWindowState.Maximized;
			Load += frmLogin_Load;
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
		private Button btnDangky;
		private Label NHOM8SHOP;
		private PictureBox pictureBox1;
		private Label label4;
		private Panel panel1;
		private PictureBox pictureBox2;
	}
}