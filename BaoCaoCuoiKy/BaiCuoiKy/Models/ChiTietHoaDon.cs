using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class ChiTietHoaDon
{
    public string MaHd { get; set; } = null!;

    public string MaLk { get; set; } = null!;

    public int? SoLuong { get; set; }

    public decimal? DonGiaBan { get; set; }

    public virtual HoaDon MaHdNavigation { get; set; } = null!;

    public virtual LinhKien MaLkNavigation { get; set; } = null!;
}
