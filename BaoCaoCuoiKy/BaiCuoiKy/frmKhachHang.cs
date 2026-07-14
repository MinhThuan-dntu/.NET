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
    public partial class frmKhachHang : Form
    {
        // Khởi tạo context kết nối Database
        QLLinhKienContext db = new QLLinhKienContext();

        public frmKhachHang()
        {
            InitializeComponent();
        }

        // 1. Hàm tải dữ liệu từ SQL lên bảng
        private void LoadData()
        {
            try
            {
                // Sử dụng đúng tên cột trong Database KhachHang
                dgvKhachHang.DataSource = db.KhachHangs.Select(kh => new
                {
                    kh.MaKh,
                    kh.TenKh,
                    kh.DienThoai
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaKH.Text)) return;

                KhachHang kh = new KhachHang();
                kh.MaKh = txtMaKH.Text;
                kh.TenKh = txtTenKH.Text;
                kh.DienThoai = txtSDT.Text;

                db.KhachHangs.Add(kh);
                db.SaveChanges();
                LoadData(); // Cập nhật lại bảng sau khi thêm
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaKH.Text;
                var kh = db.KhachHangs.FirstOrDefault(x => x.MaKh == ma);
                if (kh != null)
                {
                    kh.TenKh = txtTenKH.Text;
                    kh.DienThoai = txtSDT.Text;
                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Sửa thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaKH.Text;
                var kh = db.KhachHangs.FirstOrDefault(x => x.MaKh == ma);
                if (kh != null)
                {
                    db.KhachHangs.Remove(kh);
                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Xóa thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Đã lưu vào hệ thống!");
        }

        // Click vào dòng trên bảng hiện lên các ô nhập
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString();
                txtTenKH.Text = row.Cells["TenKH"].Value?.ToString();
                txtSDT.Text = row.Cells["DienThoai"].Value?.ToString();
            }
        }

        private void frmKhachHang_Load_1(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}