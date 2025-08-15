using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class PhuongThucThanhToan
{
    public int MaPhuongThuc { get; set; }

    public string TenPhuongThuc { get; set; } = null!;

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
}
