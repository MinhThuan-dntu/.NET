namespace BaiCuoiKy
{
    partial class frmLinhKien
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
			groupBox1 = new GroupBox();
			btnBoQua = new Button();
			btnLuu = new Button();
			btnXoa = new Button();
			btnSua = new Button();
			btnThem = new Button();
			cboLoaiLK = new ComboBox();
			txtSoLuong = new TextBox();
			txtDonGia = new TextBox();
			txtTenLK = new TextBox();
			txtMaLK = new TextBox();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			groupBox2 = new GroupBox();
			dgvLinhKien = new DataGridView();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvLinhKien).BeginInit();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnBoQua);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnSua);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(cboLoaiLK);
			groupBox1.Controls.Add(txtSoLuong);
			groupBox1.Controls.Add(txtDonGia);
			groupBox1.Controls.Add(txtTenLK);
			groupBox1.Controls.Add(txtMaLK);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(0, 0);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(800, 243);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin chi tiết";
			// 
			// btnBoQua
			// 
			btnBoQua.BackColor = Color.FromArgb(255, 128, 0);
			btnBoQua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnBoQua.Location = new Point(339, 201);
			btnBoQua.Name = "btnBoQua";
			btnBoQua.Size = new Size(86, 36);
			btnBoQua.TabIndex = 14;
			btnBoQua.Text = "Bỏ Qua";
			btnBoQua.UseVisualStyleBackColor = false;
			btnBoQua.Click += btnBoQua_Click;
			// 
			// btnLuu
			// 
			btnLuu.BackColor = Color.Lime;
			btnLuu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnLuu.Location = new Point(260, 201);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(73, 36);
			btnLuu.TabIndex = 13;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = false;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnXoa
			// 
			btnXoa.BackColor = Color.Yellow;
			btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnXoa.Location = new Point(181, 201);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(73, 36);
			btnXoa.TabIndex = 12;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = false;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnSua
			// 
			btnSua.BackColor = Color.Blue;
			btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnSua.ForeColor = SystemColors.ButtonHighlight;
			btnSua.Location = new Point(102, 201);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(73, 36);
			btnSua.TabIndex = 11;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = false;
			btnSua.Click += btnSua_Click;
			// 
			// btnThem
			// 
			btnThem.BackColor = Color.Red;
			btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThem.ForeColor = SystemColors.ButtonHighlight;
			btnThem.Location = new Point(23, 201);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(73, 36);
			btnThem.TabIndex = 10;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = false;
			btnThem.Click += btnThem_Click;
			// 
			// cboLoaiLK
			// 
			cboLoaiLK.FormattingEnabled = true;
			cboLoaiLK.Location = new Point(133, 167);
			cboLoaiLK.Name = "cboLoaiLK";
			cboLoaiLK.Size = new Size(188, 28);
			cboLoaiLK.TabIndex = 9;
			// 
			// txtSoLuong
			// 
			txtSoLuong.Location = new Point(133, 128);
			txtSoLuong.Name = "txtSoLuong";
			txtSoLuong.Size = new Size(189, 27);
			txtSoLuong.TabIndex = 8;
			// 
			// txtDonGia
			// 
			txtDonGia.Location = new Point(133, 95);
			txtDonGia.Name = "txtDonGia";
			txtDonGia.Size = new Size(189, 27);
			txtDonGia.TabIndex = 7;
			// 
			// txtTenLK
			// 
			txtTenLK.Location = new Point(134, 62);
			txtTenLK.Name = "txtTenLK";
			txtTenLK.Size = new Size(189, 27);
			txtTenLK.TabIndex = 6;
			// 
			// txtMaLK
			// 
			txtMaLK.Location = new Point(134, 29);
			txtMaLK.Name = "txtMaLK";
			txtMaLK.Size = new Size(189, 27);
			txtMaLK.TabIndex = 5;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label5.Location = new Point(23, 168);
			label5.Name = "label5";
			label5.Size = new Size(45, 23);
			label5.TabIndex = 4;
			label5.Text = "Loại:";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label4.Location = new Point(23, 132);
			label4.Name = "label4";
			label4.Size = new Size(82, 23);
			label4.TabIndex = 3;
			label4.Text = "Số lượng:";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label3.Location = new Point(23, 100);
			label3.Name = "label3";
			label3.Size = new Size(74, 23);
			label3.TabIndex = 2;
			label3.Text = "Đơn giá:";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label2.Location = new Point(23, 66);
			label2.Name = "label2";
			label2.Size = new Size(109, 23);
			label2.TabIndex = 1;
			label2.Text = "Tên linh kiện:";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.Location = new Point(23, 32);
			label1.Name = "label1";
			label1.Size = new Size(107, 23);
			label1.TabIndex = 0;
			label1.Text = "Mã linh kiện:";
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dgvLinhKien);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(0, 243);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(800, 194);
			groupBox2.TabIndex = 1;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách linh kiện";
			// 
			// dgvLinhKien
			// 
			dgvLinhKien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvLinhKien.Dock = DockStyle.Fill;
			dgvLinhKien.Location = new Point(3, 23);
			dgvLinhKien.Name = "dgvLinhKien";
			dgvLinhKien.RowHeadersWidth = 51;
			dgvLinhKien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvLinhKien.Size = new Size(794, 168);
			dgvLinhKien.TabIndex = 0;
			dgvLinhKien.CellClick += dgvLinhKien_CellClick;
			// 
			// frmLinhKien
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 437);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmLinhKien";
			Text = "frmLinhKien";
			WindowState = FormWindowState.Maximized;
			Load += frmLinhKien_Load;
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dgvLinhKien).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private Button btnBoQua;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboLoaiLK;
        private TextBox txtSoLuong;
        private TextBox txtDonGia;
        private TextBox txtTenLK;
        private TextBox txtMaLK;
        private DataGridView dgvLinhKien;
    }
}