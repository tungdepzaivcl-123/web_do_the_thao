using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class DonHang
{
    public int MaDonHang { get; set; }

    public int? MaNguoiDung { get; set; }

    public int? MaPhuongThuc { get; set; }

    public int? MaAdmin { get; set; }

    public DateTime? NgayDat { get; set; }

    public string? TrangThai { get; set; }

    public bool? DaThanhToan { get; set; }

    public decimal TongTien { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<LichSuTrangThaiDonHang> LichSuTrangThaiDonHangs { get; set; } = new List<LichSuTrangThaiDonHang>();

    public virtual Admin? MaAdminNavigation { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }

    public virtual PhuongThucThanhToan? MaPhuongThucNavigation { get; set; }
}
