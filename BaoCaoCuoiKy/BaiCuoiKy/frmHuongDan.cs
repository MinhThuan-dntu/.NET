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
    public partial class frmHuongDan : Form
    {
        public frmHuongDan()
        {
            InitializeComponent();
        }

        // Sự kiện chạy khi Form vừa mở lên
        private void frmHuongDan_Load(object sender, EventArgs e)
        {
            // Tự động bung tất cả các nhánh trong TreeView để người dùng dễ nhìn
            tvMucLuc.ExpandAll();
        }

        // Nút thoát chương trình
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form hướng dẫn
        }

        // Sự kiện quan trọng nhất: Xử lý khi nhấn vào các mục trong TreeView
        private void tvMucLuc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // Lấy tên của mục (Node) vừa được chọn
            string loaiHuongDan = e.Node.Text;

            // Xóa nội dung cũ trong RichTextBox trước khi hiện nội dung mới
            rtbNoiDung.Clear();

            // Thiết lập Font chữ mặc định cho nội dung
            rtbNoiDung.Font = new Font("Segoe UI", 11, FontStyle.Regular);

            // Kiểm tra tên mục để hiển thị nội dung phù hợp
            switch (loaiHuongDan)
            {
                case "Đăng Nhập":
                    rtbNoiDung.SelectionFont = new Font(rtbNoiDung.Font, FontStyle.Bold);
                    rtbNoiDung.AppendText("HƯỚNG DẪN ĐĂNG NHẬP\n\n");
                    rtbNoiDung.AppendText("1. Nhập chính xác Tên tài khoản và Mật khẩu.\n");
                    rtbNoiDung.AppendText("2. Nhấn nút 'Đăng nhập' để vào hệ thống.\n");
                    rtbNoiDung.AppendText("Lưu ý: Liên hệ Admin nếu quên mật khẩu.");
                    break;

                case "Bán Hàng":
                    rtbNoiDung.SelectionFont = new Font(rtbNoiDung.Font, FontStyle.Bold);
                    rtbNoiDung.AppendText("HƯỚNG DẪN LẬP HÓA ĐƠN\n\n");
                    rtbNoiDung.AppendText("- Bước 1: Chọn linh kiện từ danh sách.\n");
                    rtbNoiDung.AppendText("- Bước 2: Nhập số lượng mua.\n");
                    rtbNoiDung.AppendText("- Bước 3: Nhấn nút 'Thêm' và 'Lưu' để in hóa đơn.");
                    break;

                case "Bảo Hành":
                    rtbNoiDung.SelectionFont = new Font(rtbNoiDung.Font, FontStyle.Bold);
                    rtbNoiDung.AppendText("HƯỚNG DẪN BẢO HÀNH\n\n");
                    rtbNoiDung.AppendText("- Nhập Mã Hóa Đơn cũ để hệ thống tìm kiếm linh kiện.\n");
                    rtbNoiDung.AppendText("- Chọn đúng linh kiện lỗi và ghi chú tình trạng.\n");
                    rtbNoiDung.AppendText("- Nhấn 'Lưu' để hoàn tất phiếu bảo hành.");
                    break;

                case "Báo Cáo Doanh Thu":
                    rtbNoiDung.SelectionFont = new Font(rtbNoiDung.Font, FontStyle.Bold);
                    rtbNoiDung.AppendText("HƯỚNG DẪN XEM BÁO CÁO\n\n");
                    rtbNoiDung.AppendText("1. Chọn khoảng thời gian cần thống kê.\n");
                    rtbNoiDung.AppendText("2. Nhấn 'Xem Báo Cáo' để xem tổng doanh thu.");
                    break;

                default:
                    rtbNoiDung.Text = "Vui lòng chọn một mục cụ thể ở danh mục bên trái để xem chi tiết.";
                    break;
            }
        }

        // Các sự kiện click nhầm có thể để trống hoặc xóa đi
        private void label1_Click(object sender, EventArgs e) { }
        private void rtbNoiDung_TextChanged(object sender, EventArgs e) { }
    }
}