namespace BaiCuoiKy
{
	partial class frmDangKy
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
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			txtTenDangNhap = new TextBox();
			txtXacNhanMatKhau = new TextBox();
			txtMatKhau = new TextBox();
			btnDangKy = new Button();
			btnThoat = new Button();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(63, 20);
			label1.Name = "label1";
			label1.Size = new Size(86, 15);
			label1.TabIndex = 0;
			label1.Text = "Tên đăng nhập";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(63, 82);
			label2.Name = "label2";
			label2.Size = new Size(72, 15);
			label2.TabIndex = 1;
			label2.Text = "Nhập lại MK";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(63, 49);
			label3.Name = "label3";
			label3.Size = new Size(25, 15);
			label3.TabIndex = 2;
			label3.Text = "MK";
			// 
			// txtTenDangNhap
			// 
			txtTenDangNhap.Location = new Point(155, 12);
			txtTenDangNhap.Name = "txtTenDangNhap";
			txtTenDangNhap.Size = new Size(255, 23);
			txtTenDangNhap.TabIndex = 3;
			// 
			// txtXacNhanMatKhau
			// 
			txtXacNhanMatKhau.Location = new Point(155, 74);
			txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
			txtXacNhanMatKhau.PasswordChar = '*';
			txtXacNhanMatKhau.Size = new Size(255, 23);
			txtXacNhanMatKhau.TabIndex = 4;
			// 
			// txtMatKhau
			// 
			txtMatKhau.Location = new Point(155, 41);
			txtMatKhau.Name = "txtMatKhau";
			txtMatKhau.PasswordChar = '*';
			txtMatKhau.Size = new Size(255, 23);
			txtMatKhau.TabIndex = 5;
			// 
			// btnDangKy
			// 
			btnDangKy.Location = new Point(133, 121);
			btnDangKy.Name = "btnDangKy";
			btnDangKy.Size = new Size(75, 23);
			btnDangKy.TabIndex = 6;
			btnDangKy.Text = "Đăng ký";
			btnDangKy.UseVisualStyleBackColor = true;
			btnDangKy.Click += btnDangKy_Click;
			// 
			// btnThoat
			// 
			btnThoat.Location = new Point(261, 121);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(75, 23);
			btnThoat.TabIndex = 7;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			// 
			// frmDangKy
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(477, 174);
			Controls.Add(btnThoat);
			Controls.Add(btnDangKy);
			Controls.Add(txtMatKhau);
			Controls.Add(txtXacNhanMatKhau);
			Controls.Add(txtTenDangNhap);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "frmDangKy";
			Text = "frmDangKy";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private TextBox txtTenDangNhap;
		private TextBox txtXacNhanMatKhau;
		private TextBox txtMatKhau;
		private Button btnDangKy;
		private Button btnThoat;
	}
}