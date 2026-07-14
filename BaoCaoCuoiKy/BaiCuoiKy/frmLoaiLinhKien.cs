using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BaiCuoiKy.Models; // Quan trọng: Để nhận diện bảng LoaiLinhKien

namespace BaiCuoiKy
{
    public partial class frmLoaiLinhKien : Form
    {
        // Khởi tạo context để kết nối database
        QLLinhKienContext db = new QLLinhKienContext();

        public frmLoaiLinhKien()
        {
            InitializeComponent();
        }

		// Hàm load dữ liệu lên DataGridView
		void LoadData()
		{
			// Sử dụng 'using' để giải phóng bộ nhớ ngay sau khi load xong
			using (var context = new QLLinhKienContext())
			{
				var listLoai = context.LoaiLinhKiens
									   .Select(p => new { p.MaLoai, p.TenLoai })
									   .ToList();
				dgvLoaiLK.DataSource = null; // Xóa nguồn cũ
				dgvLoaiLK.DataSource = listLoai;
			}
		}

		// Chức năng Thêm
		private void btnThemLoai_Click(object sender, EventArgs e)
		{
			try
			{
				string maLoai = txtMaLoai.Text.Trim();

				// Kiểm tra xem mã này đã có trong database chưa
				var checkExisted = db.LoaiLinhKiens.Find(maLoai);
				if (checkExisted != null)
				{
					MessageBox.Show("Mã loại này đã tồn tại, vui lòng dùng mã khác!");
					return;
				}

				var loai = new LoaiLinhKien
				{
					MaLoai = maLoai,
					TenLoai = txtTenLoai.Text.Trim()
				};

				db.LoaiLinhKiens.Add(loai);
				db.SaveChanges();

				MessageBox.Show("Thêm loại linh kiện thành công!");
				LoadData(); // Cập nhật lại bảng ngay lập tức

				// Xóa trắng ô nhập để sẵn sàng thêm loại khác
				txtMaLoai.Clear();
				txtTenLoai.Clear();
				txtMaLoai.Focus();
			}
			catch (Exception ex)
			{
				// Nếu lỗi do Tracking, khởi tạo lại context để 'reset' bộ nhớ
				db = new QLLinhKienContext();
				var error = ex.InnerException?.InnerException?.Message ?? ex.Message;
				MessageBox.Show("Lỗi: " + error);
			}
		}

		// Chức năng Sửa
		private void btnSuaLoai_Click(object sender, EventArgs e)
		{
			try
			{
				string ma = txtMaLoai.Text;
				var loai = db.LoaiLinhKiens.Find(ma);
				if (loai != null)
				{
					loai.TenLoai = txtTenLoai.Text;
					db.SaveChanges();
					LoadData();
					MessageBox.Show("Cập nhật thành công!");
				}
			}
			catch (Exception ex)
			{
				db = new QLLinhKienContext(); // Reset context nếu lỗi
				MessageBox.Show("Lỗi khi sửa: " + ex.Message);
			}
		}

		// Chức năng Xóa
		private void btnXoaLoai_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaLoai.Text;
                var loai = db.LoaiLinhKiens.Find(ma);
                if (loai != null)
                {
                    db.LoaiLinhKiens.Remove(loai);
                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Đã xóa loại linh kiện!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: Không thể xóa vì loại này đang có linh kiện thuộc về nó!");
            }
        }

        // Click vào bảng hiện lên TextBox
        private void dgvLoaiLK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaLoai.Text = dgvLoaiLK.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTenLoai.Text = dgvLoaiLK.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }

        private void btnLuuLoai_Click(object sender, EventArgs e)
        {
            // Thường dùng chung với Thêm/Sửa, ở đây ta gọi lại LoadData để làm mới
            LoadData();
        }

        private void frmLoaiLinhKien_Load_1(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}