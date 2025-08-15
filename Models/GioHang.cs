using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class GioHang
{
    public int MaGioHang { get; set; }

    public int? MaNguoiDung { get; set; }

    public int? MaSanPham { get; set; }

    public int? MaSize { get; set; }

    public int? SoLuong { get; set; }

    public DateTime? NgayThem { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }

    public virtual SanPham? MaSanPhamNavigation { get; set; }

    public virtual Size? MaSizeNavigation { get; set; }
}
