namespace BaiCuoiKy
{
    partial class frmHoaDon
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
			label4 = new Label();
			txtMaHD = new TextBox();
			dtpNgayLap = new DateTimePicker();
			cboNhanVien = new ComboBox();
			cboKhachHang = new ComboBox();
			label5 = new Label();
			label6 = new Label();
			label7 = new Label();
			cboLinhKien = new ComboBox();
			txtSoLuong = new TextBox();
			txtDonGia = new TextBox();
			btnThemChiTiet = new Button();
			dgvChiTiet = new DataGridView();
			MaLK = new DataGridViewTextBoxColumn();
			TenLK = new DataGridViewTextBoxColumn();
			SoLuong = new DataGridViewTextBoxColumn();
			DonGia = new DataGridViewTextBoxColumn();
			ThanhTien = new DataGridViewTextBoxColumn();
			groupBox1 = new GroupBox();
			label8 = new Label();
			txtTongTien = new TextBox();
			btnThanhToan = new Button();
			btnXoa = new Button();
			btnSua = new Button();
			btnLamMoi = new Button();
			((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.Location = new Point(23, 35);
			label1.Name = "label1";
			label1.Size = new Size(111, 23);
			label1.TabIndex = 0;
			label1.Text = "Mã Hóa Đơn:";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.Location = new Point(23, 73);
			label2.Name = "label2";
			label2.Size = new Size(86, 23);
			label2.TabIndex = 1;
			label2.Text = "Ngày Lập:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.Location = new Point(23, 112);
			label3.Name = "label3";
			label3.Size = new Size(95, 23);
			label3.TabIndex = 2;
			label3.Text = "Nhân Viên:";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.Location = new Point(23, 148);
			label4.Name = "label4";
			label4.Size = new Size(107, 23);
			label4.TabIndex = 3;
			label4.Text = "Khách Hàng:";
			// 
			// txtMaHD
			// 
			txtMaHD.Location = new Point(142, 29);
			txtMaHD.Name = "txtMaHD";
			txtMaHD.Size = new Size(214, 27);
			txtMaHD.TabIndex = 4;
			// 
			// dtpNgayLap
			// 
			dtpNgayLap.CustomFormat = "";
			dtpNgayLap.Location = new Point(142, 67);
			dtpNgayLap.Name = "dtpNgayLap";
			dtpNgayLap.Size = new Size(214, 27);
			dtpNgayLap.TabIndex = 5;
			// 
			// cboNhanVien
			// 
			cboNhanVien.FormattingEnabled = true;
			cboNhanVien.Location = new Point(142, 107);
			cboNhanVien.Name = "cboNhanVien";
			cboNhanVien.Size = new Size(214, 28);
			cboNhanVien.TabIndex = 6;
			// 
			// cboKhachHang
			// 
			cboKhachHang.FormattingEnabled = true;
			cboKhachHang.Location = new Point(142, 143);
			cboKhachHang.Name = "cboKhachHang";
			cboKhachHang.Size = new Size(214, 28);
			cboKhachHang.TabIndex = 7;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label5.Location = new Point(392, 35);
			label5.Name = "label5";
			label5.Size = new Size(84, 23);
			label5.TabIndex = 8;
			label5.Text = "Linh Kiện:";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label6.Location = new Point(392, 73);
			label6.Name = "label6";
			label6.Size = new Size(86, 23);
			label6.TabIndex = 9;
			label6.Text = "Số Lượng:";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label7.Location = new Point(392, 112);
			label7.Name = "label7";
			label7.Size = new Size(76, 23);
			label7.TabIndex = 10;
			label7.Text = "Đơn Giá:";
			// 
			// cboLinhKien
			// 
			cboLinhKien.FormattingEnabled = true;
			cboLinhKien.Location = new Point(482, 29);
			cboLinhKien.Name = "cboLinhKien";
			cboLinhKien.Size = new Size(214, 28);
			cboLinhKien.TabIndex = 11;
			// 
			// txtSoLuong
			// 
			txtSoLuong.Location = new Point(482, 69);
			txtSoLuong.Name = "txtSoLuong";
			txtSoLuong.Size = new Size(214, 27);
			txtSoLuong.TabIndex = 12;
			// 
			// txtDonGia
			// 
			txtDonGia.Location = new Point(482, 107);
			txtDonGia.Name = "txtDonGia";
			txtDonGia.Size = new Size(214, 27);
			txtDonGia.TabIndex = 13;
			// 
			// btnThemChiTiet
			// 
			btnThemChiTiet.BackColor = Color.Blue;
			btnThemChiTiet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThemChiTiet.ForeColor = SystemColors.ButtonHighlight;
			btnThemChiTiet.Location = new Point(482, 140);
			btnThemChiTiet.Name = "btnThemChiTiet";
			btnThemChiTiet.Size = new Size(144, 33);
			btnThemChiTiet.TabIndex = 14;
			btnThemChiTiet.Text = "Thêm Chi Tiết";
			btnThemChiTiet.UseVisualStyleBackColor = false;
			btnThemChiTiet.Click += btnThemChiTiet_Click;
			// 
			// dgvChiTiet
			// 
			dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { MaLK, TenLK, SoLuong, DonGia, ThanhTien });
			dgvChiTiet.Dock = DockStyle.Fill;
			dgvChiTiet.Location = new Point(3, 23);
			dgvChiTiet.Name = "dgvChiTiet";
			dgvChiTiet.RowHeadersWidth = 51;
			dgvChiTiet.Size = new Size(819, 243);
			dgvChiTiet.TabIndex = 15;
			// 
			// MaLK
			// 
			MaLK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			MaLK.HeaderText = "Mã linh kiện";
			MaLK.MinimumWidth = 6;
			MaLK.Name = "MaLK";
			// 
			// TenLK
			// 
			TenLK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			TenLK.HeaderText = "Tên linh kiện";
			TenLK.MinimumWidth = 6;
			TenLK.Name = "TenLK";
			// 
			// SoLuong
			// 
			SoLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			SoLuong.HeaderText = "Số lượng";
			SoLuong.MinimumWidth = 6;
			SoLuong.Name = "SoLuong";
			// 
			// DonGia
			// 
			DonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			DonGia.HeaderText = "Đơn giá";
			DonGia.MinimumWidth = 6;
			DonGia.Name = "DonGia";
			// 
			// ThanhTien
			// 
			ThanhTien.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			ThanhTien.HeaderText = "Thành tiền";
			ThanhTien.MinimumWidth = 6;
			ThanhTien.Name = "ThanhTien";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(dgvChiTiet);
			groupBox1.Location = new Point(10, 177);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(825, 269);
			groupBox1.TabIndex = 16;
			groupBox1.TabStop = false;
			groupBox1.Text = "Chi Tiết Hóa Đơn";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label8.Location = new Point(13, 460);
			label8.Name = "label8";
			label8.Size = new Size(90, 23);
			label8.TabIndex = 17;
			label8.Text = "Tổng Tiền:";
			// 
			// txtTongTien
			// 
			txtTongTien.Location = new Point(109, 456);
			txtTongTien.Name = "txtTongTien";
			txtTongTien.Size = new Size(214, 27);
			txtTongTien.TabIndex = 18;
			// 
			// btnThanhToan
			// 
			btnThanhToan.BackColor = Color.Red;
			btnThanhToan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThanhToan.Location = new Point(343, 495);
			btnThanhToan.Name = "btnThanhToan";
			btnThanhToan.Size = new Size(254, 39);
			btnThanhToan.TabIndex = 19;
			btnThanhToan.Text = "Thanh Toán";
			btnThanhToan.UseVisualStyleBackColor = false;
			btnThanhToan.Click += btnThanhToan_Click;
			// 
			// btnXoa
			// 
			btnXoa.BackColor = Color.Yellow;
			btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnXoa.Location = new Point(523, 448);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(73, 41);
			btnXoa.TabIndex = 22;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = false;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnSua
			// 
			btnSua.BackColor = Color.Blue;
			btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnSua.ForeColor = SystemColors.ButtonHighlight;
			btnSua.Location = new Point(445, 448);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(73, 41);
			btnSua.TabIndex = 21;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = false;
			// 
			// btnLamMoi
			// 
			btnLamMoi.BackColor = Color.Red;
			btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnLamMoi.ForeColor = SystemColors.ButtonHighlight;
			btnLamMoi.Location = new Point(343, 448);
			btnLamMoi.Name = "btnLamMoi";
			btnLamMoi.Size = new Size(96, 41);
			btnLamMoi.TabIndex = 20;
			btnLamMoi.Text = "Làm Mới";
			btnLamMoi.UseVisualStyleBackColor = false;
			// 
			// frmHoaDon
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1281, 547);
			Controls.Add(btnXoa);
			Controls.Add(btnSua);
			Controls.Add(btnLamMoi);
			Controls.Add(btnThanhToan);
			Controls.Add(txtTongTien);
			Controls.Add(label8);
			Controls.Add(groupBox1);
			Controls.Add(btnThemChiTiet);
			Controls.Add(txtDonGia);
			Controls.Add(txtSoLuong);
			Controls.Add(cboLinhKien);
			Controls.Add(label7);
			Controls.Add(label6);
			Controls.Add(label5);
			Controls.Add(cboKhachHang);
			Controls.Add(cboNhanVien);
			Controls.Add(dtpNgayLap);
			Controls.Add(txtMaHD);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "frmHoaDon";
			Text = "frmHoaDon";
			WindowState = FormWindowState.Maximized;
			Load += frmHoaDon_Load;
			((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
			groupBox1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMaHD;
        private DateTimePicker dtpNgayLap;
        private ComboBox cboNhanVien;
        private ComboBox cboKhachHang;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cboLinhKien;
        private TextBox txtSoLuong;
        private TextBox txtDonGia;
        private Button btnThemChiTiet;
        private DataGridView dgvChiTiet;
        private GroupBox groupBox1;
        private Label label8;
        private TextBox txtTongTien;
        private Button btnThanhToan;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLamMoi;
        private DataGridViewTextBoxColumn MaLK;
        private DataGridViewTextBoxColumn TenLK;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}