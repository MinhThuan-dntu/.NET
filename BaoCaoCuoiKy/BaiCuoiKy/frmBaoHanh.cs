using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BaiCuoiKy
{
	public partial class frmBaoHanh : Form
	{
		// Chuỗi kết nối của bạn
		string strCon = @"Data Source=DESKTOP-QDM2UE1\SQLEXPRESS;Initial Catalog=QuanLyLinhKien;Integrated Security=True";
		SqlConnection sqlCon = null;

		public frmBaoHanh()
		{
			InitializeComponent();
		}

		private void frmBaoHanh_Load(object sender, EventArgs e)
		{
			LoadData();
		}

		void LoadData()
		{
			try
			{
				SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM BaoHanh", strCon);
				DataTable dt = new DataTable();
				adapter.Fill(dt);
				dgvBaoHanh.DataSource = dt;
			}
			catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
		}

		private void btnTimKiem_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Kiểm tra ô nhập liệu (ô chứa số 123 của bạn)
				if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
				{
					MessageBox.Show("Vui lòng nhập Mã Hóa Đơn!");
					return;
				}

				using (SqlConnection sqlCon = new SqlConnection(strCon))
				{
					sqlCon.Open();

					// 2. Câu lệnh SQL lấy thông tin chi tiết từ bảng HoaDonTongHop
					// Bạn có thể lấy thêm các cột khác nếu muốn hiện lên bảng
					string query = "SELECT MaLinhKien, TenLinhKien, SoLuong, DonGia, ThanhTien " +
								   "FROM HoaDonTongHop WHERE MaHD = @maHD";

					SqlCommand cmd = new SqlCommand(query, sqlCon);
					cmd.Parameters.AddWithValue("@maHD", txtTimKiem.Text.Trim());

					SqlDataAdapter da = new SqlDataAdapter(cmd);
					DataTable dt = new DataTable();
					da.Fill(dt);

					// 3. HIỂN THỊ LÊN DATAGRIDVIEW
					dgvBaoHanh.DataSource = dt;

					// 4. KIỂM TRA VÀ ĐIỀN VÀO CÁC Ô TEXTBOX/COMBOBOX
					if (dt.Rows.Count > 0)
					{
						// Gán mã hóa đơn vào ô liên kết
						txtMaHD_LienKet.Text = txtTimKiem.Text.Trim();

						// Đổ danh sách linh kiện vào ComboBox để chọn bảo hành
						cboLinhKien.DataSource = dt;
						cboLinhKien.DisplayMember = "TenLinhKien";
						cboLinhKien.ValueMember = "MaLinhKien";

						MessageBox.Show("Đã tìm thấy dữ liệu hóa đơn!");
					}
					else
					{
						MessageBox.Show("Không tìm thấy mã hóa đơn này trong hệ thống!");
						// Xóa trắng bảng nếu không tìm thấy
						dgvBaoHanh.DataSource = null;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			if (cboLinhKien.SelectedValue == null || string.IsNullOrEmpty(txtMaBH.Text))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ Mã BH và tìm kiếm Hóa đơn!");
				return;
			}

			try
			{
				if (sqlCon == null) sqlCon = new SqlConnection(strCon);
				if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();

				// Đảm bảo tên cột khớp với bảng BaoHanh trong SQL của bạn
				string query = "INSERT INTO BaoHanh (MaBH, MaHD, MaLK, NgayBatDau, TinhTrang, GhiChu) " +
							   "VALUES (@maBH, @maHD, @maLK, @ngay, @tinhTrang, @ghiChu)";

				SqlCommand cmd = new SqlCommand(query, sqlCon);
				cmd.Parameters.AddWithValue("@maBH", txtMaBH.Text.Trim());
				cmd.Parameters.AddWithValue("@maHD", txtMaHD_LienKet.Text.Trim());
				cmd.Parameters.AddWithValue("@maLK", cboLinhKien.SelectedValue.ToString());
				cmd.Parameters.AddWithValue("@ngay", dtpNgayHen.Value); // Ngày khách đem đến hoặc hẹn trả
				cmd.Parameters.AddWithValue("@tinhTrang", txtTinhTrang.Text.Trim());
				cmd.Parameters.AddWithValue("@ghiChu", txtCachXuLy.Text.Trim());

				cmd.ExecuteNonQuery();
				MessageBox.Show("Lưu phiếu bảo hành thành công!");
				LoadData(); // Tải lại bảng dgvBaoHanh
			}
			catch (Exception ex) { MessageBox.Show("Lỗi khi lưu: " + ex.Message); }
			finally { if (sqlCon.State == ConnectionState.Open) sqlCon.Close(); }
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			try
			{
				if (sqlCon == null) sqlCon = new SqlConnection(strCon);
				if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();

				string query = "UPDATE BaoHanh SET NgayHen=@ngay, TinhTrang=@tt, CachXuLy=@xl WHERE MaBH=@ma";
				SqlCommand cmd = new SqlCommand(query, sqlCon);
				cmd.Parameters.AddWithValue("@ma", txtMaBH.Text.Trim());
				cmd.Parameters.AddWithValue("@ngay", dtpNgayHen.Value);
				cmd.Parameters.AddWithValue("@tt", txtTinhTrang.Text.Trim());
				cmd.Parameters.AddWithValue("@xl", txtCachXuLy.Text.Trim());

				cmd.ExecuteNonQuery();
				MessageBox.Show("Cập nhật thành công!");
				LoadData();
			}
			catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
			finally { if (sqlCon.State == ConnectionState.Open) sqlCon.Close(); }
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtMaBH.Text)) return;

			if (MessageBox.Show("Bạn có chắc muốn xóa phiếu này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				try
				{
					if (sqlCon == null) sqlCon = new SqlConnection(strCon);
					if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();

					SqlCommand cmd = new SqlCommand("DELETE FROM BaoHanh WHERE MaBH=@ma", sqlCon);
					cmd.Parameters.AddWithValue("@ma", txtMaBH.Text.Trim());
					cmd.ExecuteNonQuery();
					LoadData();
					MessageBox.Show("Đã xóa!");
				}
				catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
				finally { if (sqlCon.State == ConnectionState.Open) sqlCon.Close(); }
			}
		}

		private void btnInPhieu_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Đang chuẩn bị dữ liệu in cho phiếu: " + txtMaBH.Text);
		}

		private void dgvBaoHanh_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dgvBaoHanh.Rows[e.RowIndex];
				txtMaBH.Text = row.Cells["MaBH"].Value.ToString();
				txtMaHD_LienKet.Text = row.Cells["MaHD"].Value.ToString();
				txtTinhTrang.Text = row.Cells["TinhTrang"].Value.ToString();
				txtCachXuLy.Text = row.Cells["CachXuLy"].Value.ToString();

				if (row.Cells["NgayHen"].Value != DBNull.Value)
					dtpNgayHen.Value = Convert.ToDateTime(row.Cells["NgayHen"].Value);
			}
		}

		private void frmBaoHanh_Load_1(object sender, EventArgs e)
		{

		}
	}
}