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
	public partial class frmPhieuNhap : Form
	{
		// Chỉnh sửa lại chuỗi kết nối cho đúng với Server Name của bạn trong ảnh
		string strCon = @"Data Source=DESKTOP-QDM2UE1\SQLEXPRESS;Initial Catalog=QuanLyLinhKien;Integrated Security=True";
		SqlConnection sqlCon = null;

		public frmPhieuNhap()
		{
			InitializeComponent();
		}

		private void OpenConnection()
		{
			if (sqlCon == null) sqlCon = new SqlConnection(strCon);
			if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();
		}

		private DataTable LayDuLieu(string query)
		{
			DataTable dt = new DataTable();
			try
			{
				OpenConnection();
				SqlDataAdapter da = new SqlDataAdapter(query, sqlCon);
				da.Fill(dt);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
			return dt;
		}

		private void TinhTongTien()
		{
			double tong = 0;
			foreach (DataGridViewRow row in dgvChiTiet.Rows)
			{
				if (row.Cells["ThanhTien"].Value != null)
				{
					tong += Convert.ToDouble(row.Cells["ThanhTien"].Value);
				}
			}
			txtTongTien.Text = tong.ToString();
		}

		private void frmPhieuNhap_Load(object sender, EventArgs e)
		{
			// Load Nhân viên (Giả sử bạn có bảng NhanVien riêng để chọn)
			cboNhanVien.DataSource = LayDuLieu("SELECT HoTen FROM NhanVien");
			cboNhanVien.DisplayMember = "HoTen";
			cboNhanVien.SelectedIndex = -1;

			// Load Nhà cung cấp
			cboNhaCungCap.DataSource = LayDuLieu("SELECT MaNCC, TenNCC FROM NhaCungCap");
			cboNhaCungCap.DisplayMember = "TenNCC";
			cboNhaCungCap.ValueMember = "MaNCC";
			cboNhaCungCap.SelectedIndex = -1;

			// Load Linh kiện
			cboLinhKien.DataSource = LayDuLieu("SELECT MaLK, TenLK, DonGia FROM LinhKien");
			cboLinhKien.DisplayMember = "TenLK";
			cboLinhKien.ValueMember = "MaLK";
			cboLinhKien.SelectedIndex = -1;
		}

		private void btnThemVaobang_Click(object sender, EventArgs e)
		{
			if (cboLinhKien.SelectedIndex == -1 || string.IsNullOrEmpty(txtSoLuong.Text)) return;

			int sl = int.Parse(txtSoLuong.Text);
			double dg = double.Parse(txtDonGia.Text);
			double tt = sl * dg;

			// Thêm vào DataGridView (Tạm thời trên giao diện)
			// Đảm bảo các cột trong DataGridView đặt tên (Name) là: MaLK, TenLK, SoLuong, DonGia, ThanhTien
			dgvChiTiet.Rows.Add(cboLinhKien.SelectedValue, cboLinhKien.Text, sl, dg, tt);
			TinhTongTien();
		}

		private void btnThanhToan_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtMaPN.Text) || dgvChiTiet.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
				return;
			}

			try
			{
				OpenConnection();
				foreach (DataGridViewRow row in dgvChiTiet.Rows)
				{
					if (row.IsNewRow) continue;

					// LOẠI BỎ 'ThanhTien' và 'TongTienPhieu' khỏi danh sách cột và giá trị
					string sql = @"INSERT INTO QuanLyPhieuNhap 
                         (MaPN, NgayNhap, TenNhanVien, MaNCC, MaPhieu, TenLinhKien, SoLuong, DonGia) 
                         VALUES (@mapn, @ngay, @tennv, @mancc, @maphieu, @tenlk, @sl, @dg)";

					SqlCommand cmd = new SqlCommand(sql, sqlCon);
					cmd.Parameters.AddWithValue("@mapn", txtMaPN.Text);
					cmd.Parameters.AddWithValue("@ngay", dtpNgayNhap.Value);
					cmd.Parameters.AddWithValue("@tennv", cboNhanVien.Text);
					cmd.Parameters.AddWithValue("@mancc", cboNhaCungCap.SelectedValue);
					cmd.Parameters.AddWithValue("@maphieu", row.Cells["MaLK"].Value);
					cmd.Parameters.AddWithValue("@tenlk", row.Cells["TenLK"].Value);
					cmd.Parameters.AddWithValue("@sl", row.Cells["SoLuong"].Value);
					cmd.Parameters.AddWithValue("@dg", row.Cells["DonGia"].Value);

					// Không cần cmd.Parameters cho ThanhTien và TongTienPhieu nữa

					cmd.ExecuteNonQuery();
				}
				MessageBox.Show("Lưu thành công!");
				btnLamMoi_Click(sender, e);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi lưu: " + ex.Message);
			}
		}

		private void btnLamMoi_Click(object sender, EventArgs e)
		{
			txtMaPN.Clear();
			txtSoLuong.Clear();
			dgvChiTiet.Rows.Clear();
			txtTongTien.Text = "0";
		}

		private void cboLinhKien_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cboLinhKien.SelectedItem is DataRowView row)
			{
				txtDonGia.Text = row["DonGia"].ToString();
			}
		}
	}
}