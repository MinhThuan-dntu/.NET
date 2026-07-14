namespace BaiCuoiKy
{
    partial class frmBaoCaoDoanhThu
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
			groupBox1 = new GroupBox();
			dtpDenNgay = new DateTimePicker();
			dtpTuNgay = new DateTimePicker();
			label3 = new Label();
			label2 = new Label();
			btnThongKe = new Button();
			dgvDoanhThu = new DataGridView();
			label4 = new Label();
			txtTongDoanhThu = new TextBox();
			btnInBaoCao = new Button();
			btnThoat = new Button();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.Blue;
			label1.Location = new Point(268, 9);
			label1.Name = "label1";
			label1.Size = new Size(399, 50);
			label1.TabIndex = 0;
			label1.Text = "BÁO CÁO DOANH THU";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(dtpDenNgay);
			groupBox1.Controls.Add(dtpTuNgay);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Location = new Point(12, 27);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(250, 125);
			groupBox1.TabIndex = 1;
			groupBox1.TabStop = false;
			groupBox1.Text = "Bộ Lọc Thời Gian";
			// 
			// dtpDenNgay
			// 
			dtpDenNgay.Format = DateTimePickerFormat.Short;
			dtpDenNgay.Location = new Point(100, 74);
			dtpDenNgay.Name = "dtpDenNgay";
			dtpDenNgay.Size = new Size(130, 27);
			dtpDenNgay.TabIndex = 3;
			// 
			// dtpTuNgay
			// 
			dtpTuNgay.Format = DateTimePickerFormat.Short;
			dtpTuNgay.Location = new Point(100, 32);
			dtpTuNgay.Name = "dtpTuNgay";
			dtpTuNgay.Size = new Size(130, 27);
			dtpTuNgay.TabIndex = 2;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(15, 74);
			label3.Name = "label3";
			label3.Size = new Size(75, 20);
			label3.TabIndex = 1;
			label3.Text = "Đến Ngày";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(15, 37);
			label2.Name = "label2";
			label2.Size = new Size(65, 20);
			label2.TabIndex = 0;
			label2.Text = "Từ Ngày";
			// 
			// btnThongKe
			// 
			btnThongKe.ForeColor = Color.MediumSeaGreen;
			btnThongKe.Location = new Point(288, 123);
			btnThongKe.Name = "btnThongKe";
			btnThongKe.Size = new Size(130, 29);
			btnThongKe.TabIndex = 2;
			btnThongKe.Text = "Xem Báo Cáo";
			btnThongKe.UseVisualStyleBackColor = true;
			btnThongKe.Click += btnThongKe_Click_1;
			// 
			// dgvDoanhThu
			// 
			dgvDoanhThu.AllowUserToAddRows = false;
			dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvDoanhThu.Location = new Point(12, 192);
			dgvDoanhThu.Name = "dgvDoanhThu";
			dgvDoanhThu.ReadOnly = true;
			dgvDoanhThu.RowHeadersWidth = 51;
			dgvDoanhThu.Size = new Size(776, 190);
			dgvDoanhThu.TabIndex = 3;
			dgvDoanhThu.CellContentClick += dgvDoanhThu_CellContentClick;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(12, 155);
			label4.Name = "label4";
			label4.Size = new Size(117, 20);
			label4.TabIndex = 4;
			label4.Text = "Tổng doanh thu:";
			// 
			// txtTongDoanhThu
			// 
			txtTongDoanhThu.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtTongDoanhThu.ForeColor = SystemColors.InfoText;
			txtTongDoanhThu.Location = new Point(135, 155);
			txtTongDoanhThu.Name = "txtTongDoanhThu";
			txtTongDoanhThu.ReadOnly = true;
			txtTongDoanhThu.Size = new Size(176, 31);
			txtTongDoanhThu.TabIndex = 5;
			txtTongDoanhThu.TextAlign = HorizontalAlignment.Right;
			// 
			// btnInBaoCao
			// 
			btnInBaoCao.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnInBaoCao.ForeColor = SystemColors.ActiveCaption;
			btnInBaoCao.Location = new Point(12, 388);
			btnInBaoCao.Name = "btnInBaoCao";
			btnInBaoCao.Size = new Size(142, 29);
			btnInBaoCao.TabIndex = 6;
			btnInBaoCao.Text = "Xuất Excel/In";
			btnInBaoCao.UseVisualStyleBackColor = true;
			btnInBaoCao.Click += btnInBaoCao_Click;
			// 
			// btnThoat
			// 
			btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThoat.ForeColor = Color.IndianRed;
			btnThoat.Location = new Point(160, 388);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(142, 29);
			btnThoat.TabIndex = 7;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click_1;
			// 
			// frmBaoCaoDoanhThu
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnThoat);
			Controls.Add(btnInBaoCao);
			Controls.Add(txtTongDoanhThu);
			Controls.Add(label4);
			Controls.Add(dgvDoanhThu);
			Controls.Add(btnThongKe);
			Controls.Add(groupBox1);
			Controls.Add(label1);
			Name = "frmBaoCaoDoanhThu";
			Text = "frmBaoCaoDoanhThu";
			WindowState = FormWindowState.Maximized;
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private DateTimePicker dtpTuNgay;
        private Label label3;
        private DateTimePicker dtpDenNgay;
        private Button btnThongKe;
        private DataGridView dgvDoanhThu;
        private Label label4;
        private TextBox txtTongDoanhThu;
        private Button btnInBaoCao;
        private Button btnThoat;
    }
}