using BaiCuoiKy.Models;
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
    public partial class frmLinhKien : Form
    {
        // Khai báo context để gọi dữ liệu
        QLLinhKienContext db = new QLLinhKienContext();

        public frmLinhKien()
        {
            InitializeComponent();
        }

		// Hàm load dữ liệu dùng chung
		void LoadData()
		{
			// Tạo context mới để đảm bảo lấy dữ liệu mới nhất từ SQL, không lấy từ cache
			using (var context = new QLLinhKienContext())
			{
				var listLK = context.LinhKiens.Select(p => new
				{
					p.MaLk,
					p.TenLk,
					p.DonGia,
					p.SoLuongKho,
					p.MaLoai
				}).ToList();

				dgvLinhKien.DataSource = null; // Xóa nguồn cũ
				dgvLinhKien.DataSource = listLK;
			}

			// Đổ dữ liệu vào ComboBox (chỉ cần chạy 1 lần hoặc khi có thay đổi loại)
			cboLoaiLK.DataSource = db.LoaiLinhKiens.ToList();
			cboLoaiLK.DisplayMember = "TenLoai";
			cboLoaiLK.ValueMember = "MaLoai";
		}

		private void frmLinhKien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

		// Chức năng Thêm mới
		private void btnThem_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Kiểm tra nhập liệu cơ bản (Tránh để trống)
				if (string.IsNullOrEmpty(txtMaLK.Text))
				{
					MessageBox.Show("Vui lòng nhập mã linh kiện!");
					return;
				}

				// 2. Tạo đối tượng và gán giá trị
				LinhKien lk = new LinhKien
				{
					MaLk = txtMaLK.Text.Trim(),
					TenLk = txtTenLK.Text.Trim(),
					DonGia = decimal.Parse(txtDonGia.Text),
					SoLuongKho = int.Parse(txtSoLuong.Text),
					MaLoai = cboLoaiLK.SelectedValue.ToString()
				};

				// 3. Thêm và Lưu
				db.LinhKiens.Add(lk);
				db.SaveChanges();

				MessageBox.Show("Thêm linh kiện thành công!");

				// 4. Quan trọng: Load lại dữ liệu ngay lập tức lên bảng
				LoadData();
				btnBoQua_Click(sender, e);
			}
			catch (Exception ex)
			{
				// Lấy lỗi chi tiết từ hệ thống để biết tại sao không lưu được
				var error = ex.InnerException?.InnerException?.Message ?? ex.Message;
				MessageBox.Show("Lỗi hệ thống: " + error);

				// Nếu lỗi do trùng mã, ta phải xóa đối tượng lỗi vừa add vào bộ nhớ db
				db = new QLLinhKienContext();
			}
		}

		// Chức năng Sửa
		private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaLK.Text;
                var lk = db.LinhKiens.Find(ma);
                if (lk != null)
                {
                    lk.TenLk = txtTenLK.Text;
                    lk.DonGia = decimal.Parse(txtDonGia.Text);
                    lk.SoLuongKho = int.Parse(txtSoLuong.Text);
                    lk.MaLoai = cboLoaiLK.SelectedValue.ToString();

                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Cập nhật linh kiện thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        // Chức năng Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaLK.Text;
                var lk = db.LinhKiens.Find(ma);
                if (lk != null)
                {
                    var confirm = MessageBox.Show("Bạn có chắc muốn xóa linh kiện này?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        db.LinhKiens.Remove(lk);
                        db.SaveChanges();
                        LoadData();
                        btnBoQua_Click(sender, e);
                        MessageBox.Show("Đã xóa linh kiện!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        // Nút Lưu: Ở đây thường dùng để làm mới dữ liệu hoặc kết thúc việc nhập
        private void btnLuu_Click(object sender, EventArgs e)
        {
            LoadData();
            MessageBox.Show("Dữ liệu đã được cập nhật!");
        }

        // Nút Bỏ Qua: Xóa trắng các ô nhập liệu
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            txtMaLK.Clear();
            txtTenLK.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            txtMaLK.Focus();
        }

        // Sự kiện Click vào bảng hiện dữ liệu lên ô nhập
        private void dgvLinhKien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLinhKien.Rows[e.RowIndex];
                txtMaLK.Text = row.Cells[0].Value.ToString();
                txtTenLK.Text = row.Cells[1].Value.ToString();
                txtDonGia.Text = row.Cells[2].Value.ToString();
                txtSoLuong.Text = row.Cells[3].Value.ToString();
                cboLoaiLK.SelectedValue = row.Cells[4].Value;
            }
        }
    }
}