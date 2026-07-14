namespace BaiCuoiKy
{
	partial class frmThanhToan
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
			picQR = new PictureBox();
			lblSoTien = new Label();
			btnTaoQR = new Button();
			lblNoiDung = new Label();
			((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
			SuspendLayout();
			// 
			// picQR
			// 
			picQR.Location = new Point(201, 106);
			picQR.Name = "picQR";
			picQR.Size = new Size(252, 240);
			picQR.SizeMode = PictureBoxSizeMode.Zoom;
			picQR.TabIndex = 0;
			picQR.TabStop = false;
			// 
			// lblSoTien
			// 
			lblSoTien.AutoSize = true;
			lblSoTien.Location = new Point(201, 361);
			lblSoTien.Name = "lblSoTien";
			lblSoTien.Size = new Size(58, 20);
			lblSoTien.TabIndex = 1;
			lblSoTien.Text = "So Tien";
			// 
			// btnTaoQR
			// 
			btnTaoQR.Location = new Point(359, 352);
			btnTaoQR.Name = "btnTaoQR";
			btnTaoQR.Size = new Size(94, 29);
			btnTaoQR.TabIndex = 2;
			btnTaoQR.Text = "TaoQR";
			btnTaoQR.UseVisualStyleBackColor = true;
			// 
			// lblNoiDung
			// 
			lblNoiDung.AutoSize = true;
			lblNoiDung.Location = new Point(201, 394);
			lblNoiDung.Name = "lblNoiDung";
			lblNoiDung.Size = new Size(73, 20);
			lblNoiDung.TabIndex = 3;
			lblNoiDung.Text = "Nội Dung";
			// 
			// frmThanhToan
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(677, 450);
			Controls.Add(lblNoiDung);
			Controls.Add(btnTaoQR);
			Controls.Add(lblSoTien);
			Controls.Add(picQR);
			Name = "frmThanhToan";
			Text = "frmThanhToan";
			((System.ComponentModel.ISupportInitialize)picQR).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private PictureBox picQR;
		private Label lblSoTien;
		private Button btnTaoQR;
		private Label lblNoiDung;
	}
}