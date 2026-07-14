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
    public partial class frmNhaCungCap : Form
    {
        // Khởi tạo context để làm việc với database
        QLLinhKienContext db = new QLLinhKienContext();

        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        // Hàm hỗ trợ để load dữ liệu lên DataGridView
        private void LoadData()
        {
            try
            {
                dgvNCC.DataSource = db.NhaCungCaps.Select(n => new {
                    n.MaNcc,
                    n.TenNcc,
                    n.DiaChi,
                    n.SoDienThoai
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        // 1. Tự động load dữ liệu khi mở form
        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // 2. CHỨC NĂNG THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaNCC.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã nhà cung cấp!");
                    return;
                }

                NhaCungCap ncc = new NhaCungCap();
                ncc.MaNcc = txtMaNCC.Text;
                ncc.TenNcc = txtTenNCC.Text;
                ncc.DiaChi = txtDiaChi.Text;
                ncc.SoDienThoai = txtSDT.Text;

                db.NhaCungCaps.Add(ncc);
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Thêm nhà cung cấp thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        // 3. CHỨC NĂNG SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaNCC.Text;
                var nccUpdate = db.NhaCungCaps.FirstOrDefault(n => n.MaNcc == ma);

                if (nccUpdate != null)
                {
                    nccUpdate.TenNcc = txtTenNCC.Text;
                    nccUpdate.DiaChi = txtDiaChi.Text;
                    nccUpdate.SoDienThoai = txtSDT.Text;

                    db.SaveChanges();
                    LoadData();
                    MessageBox.Show("Cập nhật thông tin thành công!");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp để sửa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        // 4. CHỨC NĂNG XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaNCC.Text;
                var nccDelete = db.NhaCungCaps.FirstOrDefault(n => n.MaNcc == ma);

                if (nccDelete != null)
                {
                    DialogResult result = MessageBox.Show("Xác nhận xóa nhà cung cấp này?", "Thông báo", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        db.NhaCungCaps.Remove(nccDelete);
                        db.SaveChanges();
                        LoadData();
                        MessageBox.Show("Xóa thành công!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        // 5. CHỨC NĂNG LƯU
        private void btnLuu_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Đã lưu mọi thay đổi vào hệ thống!");
        }

        // Sự kiện click vào dòng trên bảng hiện lên TextBox
        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNCC.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells["MaNCC"].Value?.ToString();
                txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
            }
        }
    }
}