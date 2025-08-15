using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class NhanVien
{
    public int MaNhanVien { get; set; }

    public string? HoTen { get; set; }

    public string? Email { get; set; }

    public string? SoDienThoai { get; set; }

    public string? MatKhau { get; set; }

    public string? ChucVu { get; set; }

    public DateTime? NgayTao { get; set; }

    public int? MaAdmin { get; set; }

    public virtual Admin? MaAdminNavigation { get; set; }
}
