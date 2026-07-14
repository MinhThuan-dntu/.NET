using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class PhieuNhap
{
    public string MaPn { get; set; } = null!;

    public DateTime? NgayNhap { get; set; }

    public string? MaNcc { get; set; }

    public decimal? TongTienNhap { get; set; }

    public virtual NhaCungCap? MaNccNavigation { get; set; }
}
