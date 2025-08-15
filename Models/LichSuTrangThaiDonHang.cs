using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class LichSuTrangThaiDonHang
{
    public int MaLichSu { get; set; }

    public int? MaDonHang { get; set; }

    public string? TrangThaiCu { get; set; }

    public string? TrangThaiMoi { get; set; }

    public DateTime? ThoiGian { get; set; }

    public string? GhiChu { get; set; }

    public int? MaAdmin { get; set; }

    public virtual Admin? MaAdminNavigation { get; set; }

    public virtual DonHang? MaDonHangNavigation { get; set; }
}
