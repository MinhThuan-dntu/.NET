namespace BaiCuoiKy
{
    partial class frmBaoHanh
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
			components = new System.ComponentModel.Container();
			label1 = new Label();
			txtTimKiem = new TextBox();
			btnTimKiem = new Button();
			label2 = new Label();
			txtMaBH = new TextBox();
			txtMaHD_LienKet = new TextBox();
			label3 = new Label();
			label4 = new Label();
			cboLinhKien = new ComboBox();
			label5 = new Label();
			dtpNgayHen = new DateTimePicker();
			label7 = new Label();
			txtTinhTrang = new TextBox();
			label8 = new Label();
			txtCachXuLy = new TextBox();
			dgvBaoHanh = new DataGridView();
			btnLuu = new Button();
			btnXoa = new Button();
			btnSua = new Button();
			bindingSource1 = new BindingSource(components);
			btnInPhieu = new Button();
			((System.ComponentModel.ISupportInitialize)dgvBaoHanh).BeginInit();
			((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(11, 25);
			label1.Name = "label1";
			label1.Size = new Size(214, 20);
			label1.TabIndex = 0;
			label1.Text = "Nhập Mã Hóa Đơn hoặc Serial:";
			// 
			// txtTimKiem
			// 
			txtTimKiem.Location = new Point(232, 21);
			txtTimKiem.Name = "txtTimKiem";
			txtTimKiem.Size = new Size(167, 27);
			txtTimKiem.TabIndex = 1;
			// 
			// btnTimKiem
			// 
			btnTimKiem.Location = new Point(739, 62);
			btnTimKiem.Name = "btnTimKiem";
			btnTimKiem.Size = new Size(94, 29);
			btnTimKiem.TabIndex = 2;
			btnTimKiem.Text = "Tìm kiếm";
			btnTimKiem.UseVisualStyleBackColor = true;
			btnTimKiem.Click += btnTimKiem_Click;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(11, 71);
			label2.Name = "label2";
			label2.Size = new Size(137, 20);
			label2.TabIndex = 3;
			label2.Text = "Mã phiếu bảo hành";
			// 
			// txtMaBH
			// 
			txtMaBH.Location = new Point(155, 68);
			txtMaBH.Name = "txtMaBH";
			txtMaBH.Size = new Size(244, 27);
			txtMaBH.TabIndex = 4;
			// 
			// txtMaHD_LienKet
			// 
			txtMaHD_LienKet.Location = new Point(155, 120);
			txtMaHD_LienKet.Name = "txtMaHD_LienKet";
			txtMaHD_LienKet.Size = new Size(244, 27);
			txtMaHD_LienKet.TabIndex = 6;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(11, 123);
			label3.Name = "label3";
			label3.Size = new Size(144, 20);
			label3.TabIndex = 5;
			label3.Text = "Mã hóa đơn liên kết.";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(11, 176);
			label4.Name = "label4";
			label4.Size = new Size(91, 20);
			label4.TabIndex = 7;
			label4.Text = "Tên linh kiện";
			// 
			// cboLinhKien
			// 
			cboLinhKien.FormattingEnabled = true;
			cboLinhKien.Location = new Point(119, 173);
			cboLinhKien.Name = "cboLinhKien";
			cboLinhKien.Size = new Size(281, 28);
			cboLinhKien.TabIndex = 8;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(11, 233);
			label5.Name = "label5";
			label5.Size = new Size(72, 20);
			label5.TabIndex = 9;
			label5.Text = "Ngày hẹn";
			// 
			// dtpNgayHen
			// 
			dtpNgayHen.Format = DateTimePickerFormat.Short;
			dtpNgayHen.Location = new Point(119, 228);
			dtpNgayHen.Name = "dtpNgayHen";
			dtpNgayHen.Size = new Size(281, 27);
			dtpNgayHen.TabIndex = 10;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(11, 287);
			label7.Name = "label7";
			label7.Size = new Size(76, 20);
			label7.TabIndex = 12;
			label7.Text = "Tình trạng";
			// 
			// txtTinhTrang
			// 
			txtTinhTrang.Location = new Point(119, 287);
			txtTinhTrang.Name = "txtTinhTrang";
			txtTinhTrang.Size = new Size(281, 27);
			txtTinhTrang.TabIndex = 13;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(22, 348);
			label8.Name = "label8";
			label8.Size = new Size(76, 20);
			label8.TabIndex = 14;
			label8.Text = "Cách xử lý";
			// 
			// txtCachXuLy
			// 
			txtCachXuLy.Location = new Point(119, 345);
			txtCachXuLy.Name = "txtCachXuLy";
			txtCachXuLy.Size = new Size(281, 27);
			txtCachXuLy.TabIndex = 15;
			// 
			// dgvBaoHanh
			// 
			dgvBaoHanh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvBaoHanh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvBaoHanh.Location = new Point(416, 103);
			dgvBaoHanh.Name = "dgvBaoHanh";
			dgvBaoHanh.ReadOnly = true;
			dgvBaoHanh.RowHeadersWidth = 51;
			dgvBaoHanh.Size = new Size(716, 276);
			dgvBaoHanh.TabIndex = 16;
			dgvBaoHanh.CellClick += dgvBaoHanh_CellClick;
			dgvBaoHanh.CellContentClick += dgvBaoHanh_CellClick;
			// 
			// btnLuu
			// 
			btnLuu.BackColor = Color.Lime;
			btnLuu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnLuu.Location = new Point(479, 408);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(73, 41);
			btnLuu.TabIndex = 26;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = false;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnXoa
			// 
			btnXoa.BackColor = Color.Yellow;
			btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnXoa.Location = new Point(400, 408);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(73, 41);
			btnXoa.TabIndex = 25;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = false;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnSua
			// 
			btnSua.BackColor = Color.Blue;
			btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnSua.ForeColor = SystemColors.ButtonHighlight;
			btnSua.Location = new Point(321, 408);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(73, 41);
			btnSua.TabIndex = 24;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = false;
			btnSua.Click += btnSua_Click;
			// 
			// btnInPhieu
			// 
			btnInPhieu.BackColor = Color.Red;
			btnInPhieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnInPhieu.ForeColor = Color.Transparent;
			btnInPhieu.Location = new Point(178, 408);
			btnInPhieu.Name = "btnInPhieu";
			btnInPhieu.Size = new Size(136, 41);
			btnInPhieu.TabIndex = 27;
			btnInPhieu.Text = "In phiếu";
			btnInPhieu.UseVisualStyleBackColor = false;
			btnInPhieu.Click += btnInPhieu_Click;
			// 
			// frmBaoHanh
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1176, 451);
			Controls.Add(btnInPhieu);
			Controls.Add(btnLuu);
			Controls.Add(btnXoa);
			Controls.Add(btnSua);
			Controls.Add(dgvBaoHanh);
			Controls.Add(txtCachXuLy);
			Controls.Add(label8);
			Controls.Add(txtTinhTrang);
			Controls.Add(label7);
			Controls.Add(dtpNgayHen);
			Controls.Add(label5);
			Controls.Add(cboLinhKien);
			Controls.Add(label4);
			Controls.Add(txtMaHD_LienKet);
			Controls.Add(label3);
			Controls.Add(txtMaBH);
			Controls.Add(label2);
			Controls.Add(btnTimKiem);
			Controls.Add(txtTimKiem);
			Controls.Add(label1);
			Name = "frmBaoHanh";
			Text = "frmBaoHanh";
			WindowState = FormWindowState.Maximized;
			Load += frmBaoHanh_Load_1;
			((System.ComponentModel.ISupportInitialize)dgvBaoHanh).EndInit();
			((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Label label2;
        private TextBox txtMaBH;
        private TextBox txtMaHD_LienKet;
        private Label label3;
        private Label label4;
        private ComboBox cboLinhKien;
        private Label label5;
        private DateTimePicker dtpNgayHen;
        private Label label7;
        private TextBox txtTinhTrang;
        private Label label8;
        private TextBox txtCachXuLy;
        private DataGridView dgvBaoHanh;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private BindingSource bindingSource1;
        private Button btnInPhieu;
    }
}