using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class Size
{
    public int MaSize { get; set; }

    public string TenSize { get; set; } = null!;

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual ICollection<SizeSanPham> SizeSanPhams { get; set; } = new List<SizeSanPham>();
}
