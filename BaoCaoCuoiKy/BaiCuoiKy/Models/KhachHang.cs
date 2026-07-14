using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class KhachHang
{
    public string MaKh { get; set; } = null!;

    public string? TenKh { get; set; }

    public string? DienThoai { get; set; }

    public virtual ICollection<BaoHanh> BaoHanhs { get; set; } = new List<BaoHanh>();

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
}
