using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class SizeSanPham
{
    public int MaSanPham { get; set; }

    public int MaSize { get; set; }

    public int? SoLuong { get; set; }

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;

    public virtual Size MaSizeNavigation { get; set; } = null!;
}
