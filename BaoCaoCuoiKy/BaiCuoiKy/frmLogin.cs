using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiCuoiKy
{
	public partial class frmLogin : Form
	{
		// CHUỖI KẾT NỐI
		string strCon = @"Data Source=DESKTOP-QDM2UE1\SQLEXPRESS;Initial Catalog=QuanLyLinhKien;Integrated Security=True";

		public frmLogin()
		{
			InitializeComponent();
		}

		// --- XỬ LÝ NÚT ĐĂNG NHẬP ---
		private void btnLogin_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
			{
				MessageBox.Show("Vui lòng nhập tài khoản/mật khẩu!", "Thông báo");
				return;
			}

			try
			{
				using (SqlConnection conn = new SqlConnection(strCon))
				{
					conn.Open();
					string sql = "SELECT COUNT(*) FROM NhanVien WHERE HoTen = @user AND MatKhau = @pass";
					SqlCommand cmd = new SqlCommand(sql, conn);
					cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim());
					cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

					int result = (int)cmd.ExecuteScalar();
					if (result > 0)
					{
						MessageBox.Show("Đăng nhập thành công!", "Thông báo");
						this.Hide();
						frmMain fTT = new frmMain();
						fTT.ShowDialog();
						this.Close();
					}
					else { MessageBox.Show("Sai mã nhân viên hoặc mật khẩu!", "Lỗi"); }
				}
			}
			catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
		}

		// --- XỬ LÝ NÚT THOÁT ---
		private void btnExit_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Bạn có muốn thoát chương trình không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				Application.Exit();
			}
		}

		// --- XỬ LÝ NÚT ĐĂNG KÝ (MỚI CẬP NHẬT) ---
		private void btnDangky_Click(object sender, EventArgs e)
		{
			// Khởi tạo frmDangKy và truyền 'this' (chính là frmLogin này) vào constructor
			frmDangKy registerForm = new frmDangKy(this);

			// Hiển thị form đăng ký
			registerForm.Show();

			// Ẩn form đăng nhập hiện tại
			this.Hide();
		}

		private void frmLogin_Load(object sender, EventArgs e)
		{

		}

		private void guna2PictureBox1_Click(object sender, EventArgs e)
		{

		}

		private void NHOM10SHOP_Click(object sender, EventArgs e)
		{

		}
	}
}