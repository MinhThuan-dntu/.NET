using QRCoder; // Phải có dòng này sau khi cài NuGet
using System.Drawing;
using System.Windows.Forms;

namespace BaiCuoiKy
{
	public partial class frmThanhToan : Form
	{
		public frmThanhToan(string soTien, string noiDung)
		{
			InitializeComponent();
			lblSoTien.Text = soTien;
			TaoMaQR(soTien, noiDung);
		}

		private void TaoMaQR(string soTien, string noiDung)
		{
			// Định dạng chuỗi thanh toán (Ví dụ đơn giản)
			// Nếu muốn dùng VietQR chuẩn, chuỗi sẽ phức tạp hơn chút
			string data = $"Thanh toan: {soTien} VND. Noi dung: {noiDung}";

			using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
			{
				using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q))
				{
					using (QRCode qrCode = new QRCode(qrCodeData))
					{
						Bitmap qrCodeImage = qrCode.GetGraphic(20); // 20 là độ nét
						picQR.Image = qrCodeImage;
						picQR.SizeMode = PictureBoxSizeMode.Zoom;
					}
				}
			}
		}
	}
}