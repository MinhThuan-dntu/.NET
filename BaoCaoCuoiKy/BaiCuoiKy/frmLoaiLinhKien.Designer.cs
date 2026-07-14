namespace BaiCuoiKy
{
    partial class frmLoaiLinhKien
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
            txtMaLoai = new TextBox();
            txtTenLoai = new TextBox();
            btnLuuLoai = new Button();
            btnXoaLoai = new Button();
            btnSuaLoai = new Button();
            btnThemLoai = new Button();
            groupBox1 = new GroupBox();
            dgvLoaiLK = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiLK).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 43);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã Loại:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 82);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên Loại:";
            // 
            // txtMaLoai
            // 
            txtMaLoai.Location = new Point(128, 36);
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.Size = new Size(184, 27);
            txtMaLoai.TabIndex = 2;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(128, 75);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(184, 27);
            txtTenLoai.TabIndex = 3;
            // 
            // btnLuuLoai
            // 
            btnLuuLoai.BackColor = Color.Lime;
            btnLuuLoai.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuuLoai.Location = new Point(266, 129);
            btnLuuLoai.Name = "btnLuuLoai";
            btnLuuLoai.Size = new Size(73, 36);
            btnLuuLoai.TabIndex = 17;
            btnLuuLoai.Text = "Lưu";
            btnLuuLoai.UseVisualStyleBackColor = false;
            btnLuuLoai.Click += btnLuuLoai_Click;
            // 
            // btnXoaLoai
            // 
            btnXoaLoai.BackColor = Color.Yellow;
            btnXoaLoai.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaLoai.Location = new Point(187, 129);
            btnXoaLoai.Name = "btnXoaLoai";
            btnXoaLoai.Size = new Size(73, 36);
            btnXoaLoai.TabIndex = 16;
            btnXoaLoai.Text = "Xóa";
            btnXoaLoai.UseVisualStyleBackColor = false;
            btnXoaLoai.Click += btnXoaLoai_Click;
            // 
            // btnSuaLoai
            // 
            btnSuaLoai.BackColor = Color.Blue;
            btnSuaLoai.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaLoai.ForeColor = SystemColors.ButtonHighlight;
            btnSuaLoai.Location = new Point(108, 129);
            btnSuaLoai.Name = "btnSuaLoai";
            btnSuaLoai.Size = new Size(73, 36);
            btnSuaLoai.TabIndex = 15;
            btnSuaLoai.Text = "Sửa";
            btnSuaLoai.UseVisualStyleBackColor = false;
            btnSuaLoai.Click += btnSuaLoai_Click;
            // 
            // btnThemLoai
            // 
            btnThemLoai.BackColor = Color.Red;
            btnThemLoai.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemLoai.ForeColor = SystemColors.ButtonHighlight;
            btnThemLoai.Location = new Point(29, 129);
            btnThemLoai.Name = "btnThemLoai";
            btnThemLoai.Size = new Size(73, 36);
            btnThemLoai.TabIndex = 14;
            btnThemLoai.Text = "Thêm";
            btnThemLoai.UseVisualStyleBackColor = false;
            btnThemLoai.Click += btnThemLoai_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvLoaiLK);
            groupBox1.Location = new Point(12, 187);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 251);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Loại Linh Kiện";
            // 
            // dgvLoaiLK
            // 
            dgvLoaiLK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiLK.Dock = DockStyle.Fill;
            dgvLoaiLK.Location = new Point(3, 23);
            dgvLoaiLK.Name = "dgvLoaiLK";
            dgvLoaiLK.RowHeadersWidth = 51;
            dgvLoaiLK.Size = new Size(770, 225);
            dgvLoaiLK.TabIndex = 0;
            dgvLoaiLK.CellClick += dgvLoaiLK_CellClick;
            // 
            // frmLoaiLinhKien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(btnLuuLoai);
            Controls.Add(btnXoaLoai);
            Controls.Add(btnSuaLoai);
            Controls.Add(btnThemLoai);
            Controls.Add(txtTenLoai);
            Controls.Add(txtMaLoai);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmLoaiLinhKien";
            Text = "frmLoaiLinhKien";
            WindowState = FormWindowState.Maximized;
            Load += frmLoaiLinhKien_Load_1;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoaiLK).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtMaLoai;
        private TextBox txtTenLoai;
        private Button btnLuuLoai;
        private Button btnXoaLoai;
        private Button btnSuaLoai;
        private Button btnThemLoai;
        private GroupBox groupBox1;
        private DataGridView dgvLoaiLK;
    }
}