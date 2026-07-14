namespace BaiCuoiKy
{
    partial class frmHuongDan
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
			TreeNode treeNode1 = new TreeNode("Đăng Nhập");
			TreeNode treeNode2 = new TreeNode("Bán Hàng");
			TreeNode treeNode3 = new TreeNode("Bảo Hành");
			TreeNode treeNode4 = new TreeNode("Báo Cáo Doanh Thu");
			label1 = new Label();
			splitContainer1 = new SplitContainer();
			tvMucLuc = new TreeView();
			rtbNoiDung = new RichTextBox();
			btnThoat = new Button();
			((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
			splitContainer1.Panel1.SuspendLayout();
			splitContainer1.Panel2.SuspendLayout();
			splitContainer1.SuspendLayout();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
			label1.ForeColor = SystemColors.ControlDarkDark;
			label1.Location = new Point(139, 18);
			label1.Name = "label1";
			label1.Size = new Size(326, 25);
			label1.TabIndex = 0;
			label1.Text = "HƯỚNG DẪN SỬ DỤNG HỆ THỐNG";
			label1.Click += label1_Click;
			// 
			// splitContainer1
			// 
			splitContainer1.Location = new Point(33, 61);
			splitContainer1.Name = "splitContainer1";
			// 
			// splitContainer1.Panel1
			// 
			splitContainer1.Panel1.Controls.Add(tvMucLuc);
			// 
			// splitContainer1.Panel2
			// 
			splitContainer1.Panel2.Controls.Add(rtbNoiDung);
			splitContainer1.Size = new Size(599, 265);
			splitContainer1.SplitterDistance = 198;
			splitContainer1.TabIndex = 1;
			// 
			// tvMucLuc
			// 
			tvMucLuc.Dock = DockStyle.Left;
			tvMucLuc.Location = new Point(0, 0);
			tvMucLuc.Name = "tvMucLuc";
			treeNode1.Name = "Node0";
			treeNode1.Text = "Đăng Nhập";
			treeNode2.Name = "Node1";
			treeNode2.Text = "Bán Hàng";
			treeNode3.Name = "Node2";
			treeNode3.Text = "Bảo Hành";
			treeNode4.Name = "Node3";
			treeNode4.Text = "Báo Cáo Doanh Thu";
			tvMucLuc.Nodes.AddRange(new TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode4 });
			tvMucLuc.Size = new Size(196, 265);
			tvMucLuc.TabIndex = 0;
			tvMucLuc.AfterSelect += tvMucLuc_AfterSelect;
			// 
			// rtbNoiDung
			// 
			rtbNoiDung.Dock = DockStyle.Fill;
			rtbNoiDung.Location = new Point(0, 0);
			rtbNoiDung.Name = "rtbNoiDung";
			rtbNoiDung.ReadOnly = true;
			rtbNoiDung.Size = new Size(397, 265);
			rtbNoiDung.TabIndex = 0;
			rtbNoiDung.Text = "";
			rtbNoiDung.TextChanged += rtbNoiDung_TextChanged;
			// 
			// btnThoat
			// 
			btnThoat.BackColor = Color.Red;
			btnThoat.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnThoat.ForeColor = Color.Black;
			btnThoat.Location = new Point(521, 332);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(111, 47);
			btnThoat.TabIndex = 2;
			btnThoat.Text = "THOÁT";
			btnThoat.UseVisualStyleBackColor = false;
			btnThoat.Click += btnThoat_Click;
			// 
			// frmHuongDan
			// 
			AutoScaleDimensions = new SizeF(6F, 13F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(648, 382);
			Controls.Add(btnThoat);
			Controls.Add(splitContainer1);
			Controls.Add(label1);
			Font = new Font("Microsoft Sans Serif", 8.25F);
			Name = "frmHuongDan";
			Text = "frmHuongDan";
			WindowState = FormWindowState.Maximized;
			splitContainer1.Panel1.ResumeLayout(false);
			splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
			splitContainer1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
        private SplitContainer splitContainer1;
        private TreeView tvMucLuc;
        private RichTextBox rtbNoiDung;
        private Button btnThoat;
    }
}