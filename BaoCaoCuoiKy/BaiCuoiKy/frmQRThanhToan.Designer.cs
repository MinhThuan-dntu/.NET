namespace BaiCuoiKy
{
	partial class frmQRThanhToan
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQRThanhToan));
			picQR = new PictureBox();
			lblSoTien = new Label();
			lblNoiDung = new Label();
			btnDong = new Button();
			label1 = new Label();
			cboPhuongThuc = new ComboBox();
			textBox1 = new TextBox();
			textBox2 = new TextBox();
			((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
			SuspendLayout();
			// 
			// picQR
			// 
			picQR.Image = (Image)resources.GetObject("picQR.Image");
			picQR.Location = new Point(345, -7);
			picQR.Name = "picQR";
			picQR.Size = new Size(343, 445);
			picQR.SizeMode = PictureBoxSizeMode.Zoom;
			picQR.TabIndex = 1;
			picQR.TabStop = false;
			// 
			// lblSoTien
			// 
			lblSoTien.AutoSize = true;
			lblSoTien.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblSoTien.Location = new Point(12, 275);
			lblSoTien.Name = "lblSoTien";
			lblSoTien.Size = new Size(75, 25);
			lblSoTien.TabIndex = 2;
			lblSoTien.Text = "Số Tiền";
			// 
			// lblNoiDung
			// 
			lblNoiDung.AutoSize = true;
			lblNoiDung.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblNoiDung.Location = new Point(12, 342);
			lblNoiDung.Name = "lblNoiDung";
			lblNoiDung.Size = new Size(103, 28);
			lblNoiDung.TabIndex = 3;
			lblNoiDung.Text = "Nội Dung";
			// 
			// btnDong
			// 
			btnDong.AutoEllipsis = true;
			btnDong.Location = new Point(694, 409);
			btnDong.Name = "btnDong";
			btnDong.Size = new Size(94, 29);
			btnDong.TabIndex = 4;
			btnDong.Text = "Đóng";
			btnDong.UseVisualStyleBackColor = true;
			btnDong.Click += btnDong_Click_1;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(12, 30);
			label1.Name = "label1";
			label1.Size = new Size(251, 28);
			label1.TabIndex = 5;
			label1.Text = "Phương thức thanh toán ";
			label1.Click += label1_Click;
			// 
			// cboPhuongThuc
			// 
			cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
			cboPhuongThuc.FormattingEnabled = true;
			cboPhuongThuc.Items.AddRange(new object[] { "QR Chuyển Khoản", "", "", "Tiền mặt" });
			cboPhuongThuc.Location = new Point(12, 75);
			cboPhuongThuc.Name = "cboPhuongThuc";
			cboPhuongThuc.Size = new Size(199, 28);
			cboPhuongThuc.TabIndex = 6;
			cboPhuongThuc.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
			// 
			// textBox1
			// 
			textBox1.Location = new Point(143, 343);
			textBox1.Name = "textBox1";
			textBox1.ReadOnly = true;
			textBox1.Size = new Size(196, 27);
			textBox1.TabIndex = 7;
			// 
			// textBox2
			// 
			textBox2.Location = new Point(143, 273);
			textBox2.Name = "textBox2";
			textBox2.ReadOnly = true;
			textBox2.Size = new Size(196, 27);
			textBox2.TabIndex = 8;
			// 
			// frmQRThanhToan
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(textBox2);
			Controls.Add(textBox1);
			Controls.Add(cboPhuongThuc);
			Controls.Add(label1);
			Controls.Add(btnDong);
			Controls.Add(lblNoiDung);
			Controls.Add(lblSoTien);
			Controls.Add(picQR);
			Name = "frmQRThanhToan";
			Text = "frmQRThanhToan";
			((System.ComponentModel.ISupportInitialize)picQR).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion
		private PictureBox picQR;
		private Label lblSoTien;
		private Label lblNoiDung;
		private Button btnDong;
		private Label label1;
		private ComboBox cboPhuongThuc;
		private TextBox textBox1;
		private TextBox textBox2;
	}
}