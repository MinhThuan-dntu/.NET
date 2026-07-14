using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BaiCuoiKy
{
	public partial class frmHoaDon : Form
	{
		// Sử dụng chuỗi kết nối linh hoạt
		string strCon = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyLinhKien;Integrated Security=True";

		public frmHoaDon()
		{
			InitializeComponent();
		}

		private void frmHoaDon_Load(object sender, EventArgs e)
		{
			LoadComboBoxes();
			SetupDataGridView();
			txtTongTien.Text = "0";
		}

		private void SetupDataGridView()
		{
			if (dgvChiTiet.ColumnCount == 0)
			{
				dgvChiTiet.Columns.Add("MaLK", "Mã linh kiện");
				dgvChiTiet.Columns.Add("TenLK", "Tên linh kiện");
				dgvChiTiet.Columns.Add("SoLuong", "Số lượng");
				dgvChiTiet.Columns.Add("DonGia", "Đơn giá");
				dgvChiTiet.Columns.Add("ThanhTien", "Thành tiền");
			}
		}

		private void LoadComboBoxes()
		{
			try
			{
				using (SqlConnection con = new SqlConnection(strCon))
				{
					con.Open();
					SqlDataAdapter daNV = new SqlDataAdapter("SELECT MaNV, HoTen FROM NhanVien", con);
					DataTable dtNV = new DataTable();
					daNV.Fill(dtNV);
					cboNhanVien.DataSource = dtNV;
					cboNhanVien.DisplayMember = "HoTen";
					cboNhanVien.ValueMember = "MaNV";
					cboNhanVien.SelectedIndex = -1;

					SqlDataAdapter daKH = new SqlDataAdapter("SELECT MaKH, TenKH FROM KhachHang", con);
					DataTable dtKH = new DataTable();
					daKH.Fill(dtKH);
					cboKhachHang.DataSource = dtKH;
					cboKhachHang.DisplayMember = "TenKH";
					cboKhachHang.ValueMember = "MaKH";
					cboKhachHang.SelectedIndex = -1;

					SqlDataAdapter daLK = new SqlDataAdapter("SELECT MaLK, TenLK, DonGia FROM LinhKien", con);
					DataTable dtLK = new DataTable();
					daLK.Fill(dtLK);
					cboLinhKien.DataSource = dtLK;
					cboLinhKien.DisplayMember = "TenLK";
					cboLinhKien.ValueMember = "MaLK";
					cboLinhKien.SelectedIndex = -1;
				}
			}
			catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
		}

		private void cboLinhKien_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cboLinhKien.SelectedIndex != -1 && cboLinhKien.SelectedValue != null)
			{
				if (cboLinhKien.SelectedItem is DataRowView row)
				{
					txtDonGia.Text = row["DonGia"].ToString();
				}
			}
		}

		private void btnThemChiTiet_Click(object sender, EventArgs e)
		{
			if (cboLinhKien.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtSoLuong.Text))
			{
				MessageBox.Show("Vui lòng chọn linh kiện và nhập số lượng!");
				return;
			}

			if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
			{
				MessageBox.Show("Số lượng phải là số nguyên dương!");
				return;
			}

			double donGia = double.Parse(txtDonGia.Text);
			double thanhTien = soLuong * donGia;

			foreach (DataGridViewRow row in dgvChiTiet.Rows)
			{
				if (row.Cells[0].Value?.ToString() == cboLinhKien.SelectedValue.ToString())
				{
					int slCu = Convert.ToInt32(row.Cells[2].Value);
					row.Cells[2].Value = slCu + soLuong;
					row.Cells[4].Value = (slCu + soLuong) * donGia;
					TinhTongTien();
					return;
				}
			}

			dgvChiTiet.Rows.Add(cboLinhKien.SelectedValue, cboLinhKien.Text, soLuong, donGia, thanhTien);
			TinhTongTien();
		}

		private void TinhTongTien()
		{
			double tong = 0;
			foreach (DataGridViewRow row in dgvChiTiet.Rows)
			{
				if (row.Cells[4].Value != null) // Sửa lại index 4 cho cột ThanhTien
				{
					tong += Convert.ToDouble(row.Cells[4].Value);
				}
			}
			txtTongTien.Text = tong.ToString("N0");
		}

		private void LamMoi()
		{
			txtMaHD.Clear();
			txtSoLuong.Clear();
			txtDonGia.Clear();
			txtTongTien.Text = "0";
			cboNhanVien.SelectedIndex = -1;
			cboKhachHang.SelectedIndex = -1;
			cboLinhKien.SelectedIndex = -1;
			dgvChiTiet.Rows.Clear();
		}

		private void btnLamMoi_Click(object sender, EventArgs e) => LamMoi();

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (dgvChiTiet.CurrentRow != null && !dgvChiTiet.CurrentRow.IsNewRow)
			{
				dgvChiTiet.Rows.Remove(dgvChiTiet.CurrentRow);
				TinhTongTien();
			}
		}

		// PHẦN CHỈNH SỬA CHÍNH: THANH TOÁN VÀ CHUYỂN FORM QR
		private void btnThanhToan_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtMaHD.Text) || dgvChiTiet.Rows.Count == 0)
			{
				MessageBox.Show("Vui lòng nhập mã hóa đơn và thêm ít nhất một linh kiện!", "Thông báo");
				return;
			}

			using (SqlConnection con = new SqlConnection(strCon))
			{
				try
				{
					con.Open();
					SqlTransaction trans = con.BeginTransaction();
					try
					{
						foreach (DataGridViewRow row in dgvChiTiet.Rows)
						{
							if (row.IsNewRow || row.Cells[0].Value == null) continue;

							string sqlInsert = @"INSERT INTO HoaDonTongHop 
                                       ([MaHD], [NgayLap], [TenNhanVien], [TenKhachHang], [MaLinhKien], [TenLinhKien], [SoLuong], [DonGia], [TongTienHienTai]) 
                                       VALUES (@ma, @ngay, @nv, @kh, @malk, @tenlk, @sl, @dg, @tong)";

							SqlCommand cmd = new SqlCommand(sqlInsert, con, trans);
							cmd.Parameters.AddWithValue("@ma", txtMaHD.Text.Trim());
							cmd.Parameters.AddWithValue("@ngay", dtpNgayLap.Value);
							cmd.Parameters.AddWithValue("@nv", cboNhanVien.Text);
							cmd.Parameters.AddWithValue("@kh", cboKhachHang.Text);
							cmd.Parameters.AddWithValue("@malk", row.Cells[0].Value.ToString());
							cmd.Parameters.AddWithValue("@tenlk", row.Cells[1].Value.ToString());
							cmd.Parameters.AddWithValue("@sl", Convert.ToInt32(row.Cells[2].Value));
							cmd.Parameters.AddWithValue("@dg", Convert.ToDouble(row.Cells[3].Value));

							double.TryParse(txtTongTien.Text.Replace(",", ""), out double tongTien);
							cmd.Parameters.AddWithValue("@tong", tongTien);
							cmd.ExecuteNonQuery();

							string sqlUpdateKho = "UPDATE LinhKien SET [SoLuongKho] = [SoLuongKho] - @sl_ban WHERE [MaLK] = @ma_lk";
							SqlCommand cmdUp = new SqlCommand(sqlUpdateKho, con, trans);
							cmdUp.Parameters.AddWithValue("@sl_ban", Convert.ToInt32(row.Cells[2].Value));
							cmdUp.Parameters.AddWithValue("@ma_lk", row.Cells[0].Value.ToString());
							cmdUp.ExecuteNonQuery();
						}

						trans.Commit();

						// --- BẮT ĐẦU CHUYỂN QUA FORM QR ---
						string soTienThanhToan = txtTongTien.Text.Replace(",", "").Replace(".", "");
						string maHD = txtMaHD.Text.Trim();

						// Khởi tạo Form QR và truyền dữ liệu
						// Lưu ý: Đảm bảo tên Class Form QR của bạn là frmQRThanhToan
						frmQRThanhToan frmQR = new frmQRThanhToan(soTienThanhToan, maHD);

						MessageBox.Show("Dữ liệu đã lưu. Vui lòng quét mã QR để hoàn tất thanh toán!", "Thông báo");

						// Hiện Form QR dưới dạng hộp thoại
						frmQR.ShowDialog();

						// Sau khi người dùng đóng Form QR thì mới làm mới Hóa đơn
						LamMoi();
					}
					catch (Exception ex)
					{
						trans.Rollback();
						MessageBox.Show("Lỗi thực thi SQL: " + ex.Message);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi kết nối: " + ex.Message);
				}
			}
		}
	}
}