namespace BaiCuoiKy
{
    partial class frmPhieuNhap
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
			label5 = new Label();
			txtMaPN = new TextBox();
			dtpNgayNhap = new DateTimePicker();
			cboNhanVien = new ComboBox();
			cboNhaCungCap = new ComboBox();
			label6 = new Label();
			label7 = new Label();
			label8 = new Label();
			cboLinhKien = new ComboBox();
			txtSoLuong = new TextBox();
			txtDonGia = new TextBox();
			btnThemVaobang = new Button();
			groupBox1 = new GroupBox();
			dgvChiTiet = new DataGridView();
			MaLK = new DataGridViewTextBoxColumn();
			TenLK = new DataGridViewTextBoxColumn();
			SoLuong = new DataGridViewTextBoxColumn();
			DonGia = new DataGridViewTextBoxColumn();
			ThanhTien = new DataGridViewTextBoxColumn();
			btnXoa = new Button();
			btnSua = new Button();
			btnLamMoi = new Button();
			btnThanhToan = new Button();
			txtTongTien = new TextBox();
			label9 = new Label();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(147, 20);
			label1.Name = "label1";
			label1.Size = new Size(350, 32);
			label1.TabIndex = 0;
			label1.Text = "QUẢN LÝ PHIẾU NHẬP HÀNG";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.Location = new Point(21, 64);
			label2.Name = "label2";
			label2.Size = new Size(70, 19);
			label2.TabIndex = 1;
			label2.Text = "Mã Phiếu:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.Location = new Point(21, 88);
			label3.Name = "label3";
			label3.Size = new Size(81, 19);
			label3.TabIndex = 2;
			label3.Text = "Ngày Nhập:";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.Location = new Point(21, 113);
			label4.Name = "label4";
			label4.Size = new Size(76, 19);
			label4.TabIndex = 3;
			label4.Text = "Nhân Viên:";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label5.Location = new Point(21, 139);
			label5.Name = "label5";
			label5.Size = new Size(102, 19);
			label5.TabIndex = 4;
			label5.Text = "Nhà Cung Cấp:";
			// 
			// txtMaPN
			// 
			txtMaPN.Location = new Point(147, 61);
			txtMaPN.Margin = new Padding(3, 2, 3, 2);
			txtMaPN.Name = "txtMaPN";
			txtMaPN.Size = new Size(213, 23);
			txtMaPN.TabIndex = 5;
			// 
			// dtpNgayNhap
			// 
			dtpNgayNhap.Location = new Point(147, 86);
			dtpNgayNhap.Margin = new Padding(3, 2, 3, 2);
			dtpNgayNhap.Name = "dtpNgayNhap";
			dtpNgayNhap.Size = new Size(213, 23);
			dtpNgayNhap.TabIndex = 6;
			// 
			// cboNhanVien
			// 
			cboNhanVien.FormattingEnabled = true;
			cboNhanVien.Location = new Point(147, 110);
			cboNhanVien.Margin = new Padding(3, 2, 3, 2);
			cboNhanVien.Name = "cboNhanVien";
			cboNhanVien.Size = new Size(213, 23);
			cboNhanVien.TabIndex = 7;
			// 
			// cboNhaCungCap
			// 
			cboNhaCungCap.FormattingEnabled = true;
			cboNhaCungCap.Location = new Point(147, 135);
			cboNhaCungCap.Margin = new Padding(3, 2, 3, 2);
			cboNhaCungCap.Name = "cboNhaCungCap";
			cboNhaCungCap.Size = new Size(213, 23);
			cboNhaCungCap.TabIndex = 8;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label6.Location = new Point(395, 64);
			label6.Name = "label6";
			label6.Size = new Size(68, 19);
			label6.TabIndex = 9;
			label6.Text = "Linh Kiện:";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label7.Location = new Point(395, 88);
			label7.Name = "label7";
			label7.Size = new Size(70, 19);
			label7.TabIndex = 10;
			label7.Text = "Số Lượng:";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label8.Location = new Point(395, 113);
			label8.Name = "label8";
			label8.Size = new Size(99, 19);
			label8.TabIndex = 11;
			label8.Text = "Đơn Giá Nhập:";
			// 
			// cboLinhKien
			// 
			cboLinhKien.FormattingEnabled = true;
			cboLinhKien.Location = new Point(505, 60);
			cboLinhKien.Margin = new Padding(3, 2, 3, 2);
			cboLinhKien.Name = "cboLinhKien";
			cboLinhKien.Size = new Size(213, 23);
			cboLinhKien.TabIndex = 12;
			// 
			// txtSoLuong
			// 
			txtSoLuong.Location = new Point(505, 86);
			txtSoLuong.Margin = new Padding(3, 2, 3, 2);
			txtSoLuong.Name = "txtSoLuong";
			txtSoLuong.Size = new Size(213, 23);
			txtSoLuong.TabIndex = 13;
			// 
			// txtDonGia
			// 
			txtDonGia.Location = new Point(505, 110);
			txtDonGia.Margin = new Padding(3, 2, 3, 2);
			txtDonGia.Name = "txtDonGia";
			txtDonGia.Size = new Size(213, 23);
			txtDonGia.TabIndex = 14;
			// 
			// btnThemVaobang
			// 
			btnThemVaobang.BackColor = Color.Red;
			btnThemVaobang.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThemVaobang.ForeColor = SystemColors.ButtonHighlight;
			btnThemVaobang.Location = new Point(467, 134);
			btnThemVaobang.Margin = new Padding(3, 2, 3, 2);
			btnThemVaobang.Name = "btnThemVaobang";
			btnThemVaobang.Size = new Size(155, 29);
			btnThemVaobang.TabIndex = 15;
			btnThemVaobang.Text = "Thêm Vào Bảng";
			btnThemVaobang.UseVisualStyleBackColor = false;
			btnThemVaobang.Click += btnThemVaobang_Click;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(dgvChiTiet);
			groupBox1.Location = new Point(10, 160);
			groupBox1.Margin = new Padding(3, 2, 3, 2);
			groupBox1.Name = "groupBox1";
			groupBox1.Padding = new Padding(3, 2, 3, 2);
			groupBox1.Size = new Size(412, 177);
			groupBox1.TabIndex = 17;
			groupBox1.TabStop = false;
			groupBox1.Text = "Chi Tiết";
			// 
			// dgvChiTiet
			// 
			dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { MaLK, TenLK, SoLuong, DonGia, ThanhTien });
			dgvChiTiet.Dock = DockStyle.Fill;
			dgvChiTiet.Location = new Point(3, 18);
			dgvChiTiet.Margin = new Padding(3, 2, 3, 2);
			dgvChiTiet.Name = "dgvChiTiet";
			dgvChiTiet.RowHeadersWidth = 51;
			dgvChiTiet.Size = new Size(406, 157);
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
			// btnXoa
			// 
			btnXoa.BackColor = Color.Yellow;
			btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnXoa.Location = new Point(654, 252);
			btnXoa.Margin = new Padding(3, 2, 3, 2);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(64, 31);
			btnXoa.TabIndex = 29;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = false;
			// 
			// btnSua
			// 
			btnSua.BackColor = Color.Blue;
			btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnSua.ForeColor = SystemColors.ButtonHighlight;
			btnSua.Location = new Point(558, 252);
			btnSua.Margin = new Padding(3, 2, 3, 2);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(64, 31);
			btnSua.TabIndex = 28;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = false;
			// 
			// btnLamMoi
			// 
			btnLamMoi.BackColor = Color.Red;
			btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnLamMoi.ForeColor = SystemColors.ButtonHighlight;
			btnLamMoi.Location = new Point(447, 252);
			btnLamMoi.Margin = new Padding(3, 2, 3, 2);
			btnLamMoi.Name = "btnLamMoi";
			btnLamMoi.Size = new Size(84, 31);
			btnLamMoi.TabIndex = 27;
			btnLamMoi.Text = "Làm Mới";
			btnLamMoi.UseVisualStyleBackColor = false;
			btnLamMoi.Click += btnLamMoi_Click;
			// 
			// btnThanhToan
			// 
			btnThanhToan.BackColor = Color.Red;
			btnThanhToan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThanhToan.Location = new Point(447, 284);
			btnThanhToan.Margin = new Padding(3, 2, 3, 2);
			btnThanhToan.Name = "btnThanhToan";
			btnThanhToan.Size = new Size(291, 29);
			btnThanhToan.TabIndex = 26;
			btnThanhToan.Text = "Thanh Toán";
			btnThanhToan.UseVisualStyleBackColor = false;
			btnThanhToan.Click += btnThanhToan_Click;
			// 
			// txtTongTien
			// 
			txtTongTien.Location = new Point(530, 218);
			txtTongTien.Margin = new Padding(3, 2, 3, 2);
			txtTongTien.Name = "txtTongTien";
			txtTongTien.ReadOnly = true;
			txtTongTien.Size = new Size(188, 23);
			txtTongTien.TabIndex = 25;
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label9.Location = new Point(446, 221);
			label9.Name = "label9";
			label9.Size = new Size(72, 19);
			label9.TabIndex = 24;
			label9.Text = "Tổng Tiền:";
			// 
			// frmPhieuNhap
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(742, 338);
			Controls.Add(btnXoa);
			Controls.Add(btnSua);
			Controls.Add(btnLamMoi);
			Controls.Add(btnThanhToan);
			Controls.Add(txtTongTien);
			Controls.Add(label9);
			Controls.Add(groupBox1);
			Controls.Add(btnThemVaobang);
			Controls.Add(txtDonGia);
			Controls.Add(txtSoLuong);
			Controls.Add(cboLinhKien);
			Controls.Add(label8);
			Controls.Add(label7);
			Controls.Add(label6);
			Controls.Add(cboNhaCungCap);
			Controls.Add(cboNhanVien);
			Controls.Add(dtpNgayNhap);
			Controls.Add(txtMaPN);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Margin = new Padding(3, 2, 3, 2);
			Name = "frmPhieuNhap";
			Text = "frmPhieuNhap";
			WindowState = FormWindowState.Maximized;
			Load += frmPhieuNhap_Load;
			groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMaPN;
        private DateTimePicker dtpNgayNhap;
        private ComboBox cboNhanVien;
        private ComboBox cboNhaCungCap;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cboLinhKien;
        private TextBox txtSoLuong;
        private TextBox txtDonGia;
        private Button btnThemVaobang;
        private GroupBox groupBox1;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn MaLK;
        private DataGridViewTextBoxColumn TenLK;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn ThanhTien;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLamMoi;
        private Button btnThanhToan;
        private TextBox txtTongTien;
        private Label label9;
    }
}