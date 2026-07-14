using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BaiCuoiKy
{
	public partial class frmDangKy : Form
	{
		private Form _loginForm;
		// Cập nhật Database đúng theo hình ảnh của bạn: QuanLyLinhKien
		string connectionString = @"Data Source=DESKTOP-QDM2UE1\SQLEXPRESS;Initial Catalog=QuanLyLinhKien;Integrated Security=True";

		public frmDangKy()
		{
			InitializeComponent();
		}

		public frmDangKy(Form loginForm)
		{
			InitializeComponent();
			_loginForm = loginForm;
		}

		private void btnDangKy_Click(object sender, EventArgs e)
		{
			string hoTen = txtTenDangNhap.Text.Trim(); // Giả sử TextBox này nhập Họ Tên
			string pass = txtMatKhau.Text.Trim();
			string confirm = txtXacNhanMatKhau.Text.Trim();

			if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(pass))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
				return;
			}

			if (pass != confirm)
			{
				MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi");
				return;
			}

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					conn.Open();

					// 1. Tạo MaNV tự động (Ví dụ: nv06)
					string newMaNV = GenerateNextMaNV(conn);

					// 2. Thêm mới tài khoản vào bảng dbo.NhanVien
					// Chèn mặc định Quyen là 'Staff' như trong ảnh
					string insertQuery = "INSERT INTO dbo.NhanVien (MaNV, HoTen, MatKhau, Quyen) VALUES (@ma, @ten, @pass, @quyen)";

					using (SqlCommand cmdInsert = new SqlCommand(insertQuery, conn))
					{
						cmdInsert.Parameters.AddWithValue("@ma", newMaNV);
						cmdInsert.Parameters.AddWithValue("@ten", hoTen);
						cmdInsert.Parameters.AddWithValue("@pass", pass);
						cmdInsert.Parameters.AddWithValue("@quyen", "Staff");

						cmdInsert.ExecuteNonQuery();
					}

					MessageBox.Show($"Đăng ký thành công! Mã nhân viên của bạn là: {newMaNV}", "Thành công");

					// 3. Quay về form Login
					QuayVeLogin();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message, "Lỗi kết nối");
			}
		}

		// Hàm tạo mã nhân viên tự động nv01, nv02...
		private string GenerateNextMaNV(SqlConnection conn)
		{
			string query = "SELECT TOP 1 MaNV FROM dbo.NhanVien WHERE MaNV LIKE 'nv%' ORDER BY MaNV DESC";
			SqlCommand cmd = new SqlCommand(query, conn);
			object result = cmd.ExecuteScalar();

			if (result == null || result == DBNull.Value)
			{
				return "nv01";
			}
			else
			{
				string lastMaNV = result.ToString(); // Ví dụ: "nv05"
				int number = int.Parse(lastMaNV.Substring(2)); // Lấy phần số "05" -> 5
				number++; // Tăng lên 6
				return "nv" + number.ToString("D2"); // Định dạng lại thành "nv06"
			}
		}

		private void QuayVeLogin()
		{
			if (_loginForm != null)
			{
				_loginForm.Show();
				this.Close();
			}
			else
			{
				frmLogin login = new frmLogin();
				login.Show();
				this.Hide();
			}
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			base.OnFormClosing(e);
			if (_loginForm != null && !_loginForm.Visible)
			{
				_loginForm.Show();
			}
		}
	}
}