using System;
using System.Windows.Forms;

namespace BaiCuoiKy
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // Hàm dùng chung để mở form con bên trong form chính (MDI)
        private void OpenChildForm(Form childForm)
        {
            // Kiểm tra xem form con này đã được mở chưa
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == childForm.Name)
                {
                    f.Activate(); // Nếu mở rồi thì đưa nó lên trên cùng
                    return;
                }
            }

            // Nếu chưa mở, thiết lập cha là frmMain và hiển thị
            childForm.MdiParent = this;
            childForm.StartPosition = FormStartPosition.CenterScreen;
            childForm.Show();
        }

        // ==========================================
        // NHÓM HỆ THỐNG
        // ==========================================
        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin f = new frmLogin();
            f.ShowDialog(); // Riêng Login nên để ShowDialog để bắt buộc đăng nhập
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Hide();
                frmLogin f = new frmLogin();
                f.ShowDialog();
                this.Close();
            }
        }

        private void thoátToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ==========================================
        // NHÓM DANH MỤC (Dùng OpenChildForm)
        // ==========================================
        private void linhKiệnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLinhKien());
        }

        private void loạiLinhKiệnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLoaiLinhKien());
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
        }

        private void nhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhaCungCap());
        }

        // ==========================================
        // NHÓM NGHIỆP VỤ
        // ==========================================
        private void phiếuNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmPhieuNhap());
        }

        private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDon());
        }

        // ==========================================
        // NHÓM TRA CỨU & BÁO CÁO
        // ==========================================
        private void bảoHànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBaoHanh());
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBaoCaoDoanhThu());
        }

        private void hướngDẫnSửDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHuongDan());
        }

        private void thoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Có thể thêm code xử lý khi vừa mở form chính ở đây
        }
    }
}