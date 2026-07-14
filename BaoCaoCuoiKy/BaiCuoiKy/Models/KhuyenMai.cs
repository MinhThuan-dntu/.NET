using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class KhuyenMai
{
    public string MaKm { get; set; } = null!;

    public string? TenChuongTrinh { get; set; }

    public int? PhanTramGiam { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }
}
