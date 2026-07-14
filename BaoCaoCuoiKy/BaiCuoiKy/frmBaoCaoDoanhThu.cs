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
	public partial class frmBaoCaoDoanhThu : Form
	{
		// Chuỗi kết nối đến SQL (Dựa trên thông tin MSI\SQLEXPRESS của bạn)
		// Sửa dấu chấm thành tên máy của bạn
		string strCon = @"Data Source=DESKTOP-QDM2UE1\SQLEXPRESS;Initial Catalog=QuanLyLinhKien;Integrated Security=True";
		SqlConnection sqlCon = null;

		public frmBaoCaoDoanhThu()
		{
			InitializeComponent();
		}

		// Hàm mở kết nối an toàn
		private void OpenConnection()
		{
			if (sqlCon == null) sqlCon = new SqlConnection(strCon);
			if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();
		}

		// Hàm tính tổng doanh thu từ DataGridView
		private void TinhTongDoanhThu()
		{
			decimal tong = 0;
			foreach (DataGridViewRow row in dgvDoanhThu.Rows)
			{
				if (row.Cells["TongTienHienTai"].Value != null && row.Cells["TongTienHienTai"].Value != DBNull.Value)
				{
					tong += Convert.ToDecimal(row.Cells["TongTienHienTai"].Value);
				}
			}
			// Hiển thị định dạng tiền tệ VNĐ vào TextBox tổng
			txtTongDoanhThu.Text = tong.ToString("N0") + " VNĐ";
		}

		// Sự kiện khi nhấn nút "Xem Báo Cáo" (Thống kê)
		private void btnThongKe_Click(object sender, EventArgs e)
		{
			try
			{
				OpenConnection();

				// Câu lệnh SQL lấy hóa đơn trong khoảng ngày đã chọn
				string query = "SELECT MaHD, NgayLap, TongTienHienTai FROM HoaDonTongHop WHERE NgayLap BETWEEN @TuNgay AND @DenNgay";

				SqlCommand cmd = new SqlCommand(query, sqlCon);

				// Lấy giá trị từ 2 DateTimePicker trên giao diện của bạn
				cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
				cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1)); // Lấy đến cuối ngày

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				// Đổ dữ liệu vào DataGridView
				dgvDoanhThu.DataSource = dt;

				// Tự động tính tổng doanh thu
				TinhTongDoanhThu();

				if (dt.Rows.Count == 0)
				{
					MessageBox.Show("Không có dữ liệu doanh thu trong khoảng thời gian này!", "Thông báo");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thống kê: " + ex.Message, "Lỗi");
			}
			finally
			{
				if (sqlCon.State == ConnectionState.Open) sqlCon.Close();
			}
		}

		// Sự kiện nút Thoát
		private void btnThoat_Click(object sender, EventArgs e)
		{
			DialogResult dr = MessageBox.Show("Bạn có muốn đóng báo cáo không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				this.Close();
			}
		}

		// Sự kiện xuất Excel hoặc In (Nếu bạn chưa cài thư viện Excel, hiện thông báo tạm thời)
		private void btnInBaoCao_Click(object sender, EventArgs e)
		{
			if (dgvDoanhThu.Rows.Count > 0)
			{
				MessageBox.Show("Chức năng xuất báo cáo Excel/In đang được chuẩn bị!", "Thông báo");
				// Tại đây bạn có thể viết code dùng Microsoft.Office.Interop.Excel để xuất file
			}
			else
			{
				MessageBox.Show("Vui lòng thực hiện thống kê dữ liệu trước khi in!", "Cảnh báo");
			}
		}

		// --- CÁC SỰ KIỆN PHỤ KHÔNG DÙNG ĐẾN ---
		private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
		{
			// Có thể đặt ngày mặc định là đầu tháng đến cuối tháng khi vừa mở form
			dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
			dtpDenNgay.Value = DateTime.Now;
		}

		// Xử lý các sự kiện click nhầm (tránh lỗi build)
		private void btnThongKe_Click_1(object sender, EventArgs e) { btnThongKe_Click(sender, e); }
		private void btnThoat_Click_1(object sender, EventArgs e) { btnThoat_Click(sender, e); }

		private void dgvDoanhThu_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}
	}
}