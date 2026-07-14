using System;
using System.Collections.Generic;

namespace BaiCuoiKy.Models;

public partial class LoaiLinhKien
{
    public string MaLoai { get; set; } = null!;

    public string TenLoai { get; set; } = null!;

    public virtual ICollection<LinhKien> LinhKiens { get; set; } = new List<LinhKien>();
}
