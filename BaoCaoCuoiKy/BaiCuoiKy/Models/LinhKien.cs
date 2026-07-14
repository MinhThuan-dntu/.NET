using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class LinhKien
{
    public string MaLk { get; set; } = null!;

    public string TenLk { get; set; } = null!;

    public decimal? DonGia { get; set; }

    public int? SoLuongKho { get; set; }

    public string? MaLoai { get; set; }

    public virtual ICollection<BaoHanh> BaoHanhs { get; set; } = new List<BaoHanh>();

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual LoaiLinhKien? MaLoaiNavigation { get; set; }
}
