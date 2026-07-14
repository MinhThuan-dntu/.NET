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
    public partial class frmNhanVien : Form
    {
        // Khởi tạo context để làm việc với database QuanLyLinhKien
        QLLinhKienContext db = new QLLinhKienContext();

        public frmNhanVien()
        {
            InitializeComponent();
        }

        // Hàm load lại dữ liệu lên DataGridView - Sử dụng đúng tên cột trong SQL
        private void LoadData()
        {
            try
            {
                // Phải dùng MaVn (chữ n viết thường) theo đúng Model của bạn
                dgvNhanVien.DataSource = db.NhanViens.Select(nv => new
                {
                    nv.MaNv,
                    nv.HoTen,
                    nv.MatKhau,
                    nv.Quyen
                }).ToList();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // 1. CHỨC NĂNG THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã nhân viên!");
                    return;
                }

                NhanVien nv = new NhanVien();
                nv.MaNv = txtMaNV.Text;
                nv.HoTen = txtTenNV.Text;  // Gán vào cột HoTen
                nv.MatKhau = txtMK.Text;   // Gán vào cột MatKhau
                nv.Quyen = txtQuyen.Text;  // Gán vào cột Quyen

                db.NhanViens.Add(nv);
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Thêm nhân viên thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi thêm: " + ex.Message); }
        }

        // 2. CHỨC NĂNG SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaNV.Text;
                var nvUpdate = db.NhanViens.FirstOrDefault(nv => nv.MaNv == ma);

                if (nvUpdate != null)
                {
                    nvUpdate.HoTen = txtTenNV.Text;
                    nvUpdate.MatKhau = txtMK.Text;
                    nvUpdate.Quyen = txtQuyen.Text;

                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Cập nhật thành công!");
                }
                else { MessageBox.Show("Không tìm thấy nhân viên!"); }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi sửa: " + ex.Message); }
        }

        // 3. CHỨC NĂNG XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaNV.Text;
                var nvDelete = db.NhanViens.FirstOrDefault(nv => nv.MaNv == ma);

                if (nvDelete != null)
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        db.NhanViens.Remove(nvDelete);
                        db.SaveChanges();
                        LoadData();
                        MessageBox.Show("Xóa thành công!");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Dữ liệu đã được lưu!");
        }

        // Sự kiện hiển thị ngược dữ liệu từ bảng lên các ô nhập liệu
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
                txtTenNV.Text = row.Cells["HoTen"].Value?.ToString(); // Cột HoTen trong SQL
                txtMK.Text = row.Cells["MatKhau"].Value?.ToString();   // Cột MatKhau trong SQL
                txtQuyen.Text = row.Cells["Quyen"].Value?.ToString(); // Cột Quyen trong SQL
            }
        }

        // Các sự kiện TextChanged để trống
        private void txtMaNV_TextChanged(object sender, EventArgs e) { }
        private void txtTenNV_TextChanged(object sender, EventArgs e) { }
        private void txtMK_TextChanged(object sender, EventArgs e) { }
        private void txtQuyen_TextChanged(object sender, EventArgs e) { }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}