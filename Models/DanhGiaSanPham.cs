using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class DanhGiaSanPham
{
    public int MaDanhGia { get; set; }

    public int? MaNguoiDung { get; set; }

    public int? MaSanPham { get; set; }

    public string? NoiDung { get; set; }

    public int? SoSao { get; set; }

    public DateTime? NgayDanhGia { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }

    public virtual SanPham? MaSanPhamNavigation { get; set; }
}
