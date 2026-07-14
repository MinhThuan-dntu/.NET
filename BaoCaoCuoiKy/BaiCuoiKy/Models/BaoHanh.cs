using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class BaoHanh
{
    public string MaBh { get; set; } = null!;

    public string? MaLk { get; set; }

    public string? MaKh { get; set; }

    public DateTime? NgayBatDau { get; set; }

    public int? ThoiHanThang { get; set; }

    public string? GhiChu { get; set; }

    public virtual KhachHang? MaKhNavigation { get; set; }

    public virtual LinhKien? MaLkNavigation { get; set; }
}
