using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class HoaDon
{
    public string MaHd { get; set; } = null!;

    public DateTime? NgayLap { get; set; }

    public string? MaNv { get; set; }

    public string? MaKh { get; set; }

    public decimal? TongTien { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual KhachHang? MaKhNavigation { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
