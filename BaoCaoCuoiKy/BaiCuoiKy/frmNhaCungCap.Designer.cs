namespace BaiCuoiKy
{
    partial class frmNhaCungCap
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
            txtSDT = new TextBox();
            txtDiaChi = new TextBox();
            txtTenNCC = new TextBox();
            txtMaNCC = new TextBox();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox1 = new GroupBox();
            dgvNCC = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNCC).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 69);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 0;
            label1.Text = "TênNCC:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 35);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 1;
            label2.Text = "MãNCC:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 103);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 2;
            label3.Text = "Địa Chỉ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(71, 137);
            label4.Name = "label4";
            label4.Size = new Size(105, 20);
            label4.TabIndex = 3;
            label4.Text = "Số Điện Thoại:";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(182, 130);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(200, 27);
            txtSDT.TabIndex = 4;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(182, 94);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(200, 27);
            txtDiaChi.TabIndex = 5;
            // 
            // txtTenNCC
            // 
            txtTenNCC.Location = new Point(182, 61);
            txtTenNCC.Name = "txtTenNCC";
            txtTenNCC.Size = new Size(200, 27);
            txtTenNCC.TabIndex = 6;
            // 
            // txtMaNCC
            // 
            txtMaNCC.Location = new Point(182, 28);
            txtMaNCC.Name = "txtMaNCC";
            txtMaNCC.Size = new Size(200, 27);
            txtMaNCC.TabIndex = 7;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.Lime;
            btnLuu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(317, 176);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(73, 36);
            btnLuu.TabIndex = 17;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Yellow;
            btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(238, 176);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(73, 36);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Blue;
            btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = SystemColors.ButtonHighlight;
            btnSua.Location = new Point(159, 176);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(73, 36);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Red;
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = SystemColors.ButtonHighlight;
            btnThem.Location = new Point(80, 176);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(73, 36);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvNCC);
            groupBox1.Location = new Point(12, 218);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(783, 226);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Nhà Cung Cấp";
            // 
            // dgvNCC
            // 
            dgvNCC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNCC.Dock = DockStyle.Fill;
            dgvNCC.Location = new Point(3, 23);
            dgvNCC.Name = "dgvNCC";
            dgvNCC.RowHeadersWidth = 51;
            dgvNCC.Size = new Size(777, 200);
            dgvNCC.TabIndex = 0;
            dgvNCC.CellClick += dgvNCC_CellClick;
            // 
            // frmNhaCungCap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtMaNCC);
            Controls.Add(txtTenNCC);
            Controls.Add(txtDiaChi);
            Controls.Add(txtSDT);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmNhaCungCap";
            Text = "frmNhaCungCap";
            WindowState = FormWindowState.Maximized;
            Load += frmNhaCungCap_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNCC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtSDT;
        private TextBox txtDiaChi;
        private TextBox txtTenNCC;
        private TextBox txtMaNCC;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private GroupBox groupBox1;
        private DataGridView dgvNCC;
    }
}