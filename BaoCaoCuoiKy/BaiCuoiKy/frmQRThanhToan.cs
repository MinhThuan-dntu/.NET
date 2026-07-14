using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiCuoiKy
{
	public partial class frmQRThanhToan : Form
	{
		// Khai báo các biến để nhận dữ liệu từ Form Hóa Đơn truyền sang
		private string _soTien;
		private string _maLK;

		// Constructor nhận dữ liệu
		public frmQRThanhToan(string soTien, string maLK)
		{
			InitializeComponent();
			this._soTien = soTien;
			this._maLK = maLK;
		}

		// Sự kiện Load: Khi Form mở lên sẽ tự động chạy hàm tạo QR
		private void frmQRThanhToan_Load(object sender, EventArgs e)
		{
			TaoMaQR(_soTien, _maLK);
		}

		private void TaoMaQR(string soTien, string maLK)
		{
			try
			{
				// 1. Thông tin ngân hàng của bạn (Hãy thay đổi cho đúng tài khoản của bạn)
				string nganHang = "MB"; // Mã ngân hàng (MB, VCB, ACB...)
				string stk = "0123456789"; // Số tài khoản ngân hàng
				string tenChuTK = "VU MINH THUAN"; // Tên chủ tài khoản không dấu
				string noiDung = "Thanh toan " + maLK;

				// Xử lý chuỗi số tiền: Loại bỏ dấu . hoặc , nếu có để API nhận diện đúng số
				string soTienXuLy = soTien.Replace(".", "").Replace(",", "");

				// 2. Tạo đường dẫn link ảnh QR (Sử dụng API VietQR)
				// Template 'template' hoặc 'compact' để giao diện đẹp như ảnh bạn chụp
				string url = $"https://img.vietqr.io/image/{nganHang}-{stk}-template.jpg?amount={soTienXuLy}&addInfo={Uri.EscapeDataString(noiDung)}&accountName={Uri.EscapeDataString(tenChuTK)}";

				// 3. Cấu hình PictureBox và Load ảnh từ Internet
				picQR.SizeMode = PictureBoxSizeMode.Zoom;
				picQR.Load(url);

				// 4. Hiển thị thông tin chi tiết lên các Label bên trái
				lblSoTien.Text = "Số tiền: " + string.Format("{0:N0}", decimal.Parse(soTienXuLy)) + " VNĐ";
				lblNoiDung.Text = "Nội dung: " + noiDung;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tạo mã QR: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Chức năng nút Đóng
		private void btnDong_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Nếu bạn muốn nhấn nút X của Windows mà vẫn đóng bình thường
		private void frmQRThanhToan_FormClosing(object sender, FormClosingEventArgs e)
		{
			// Giải phóng bộ nhớ ảnh khi đóng form
			if (picQR.Image != null)
			{
				picQR.Image.Dispose();
			}
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void btnDong_Click_1(object sender, EventArgs e)
		{

		}
	}
}