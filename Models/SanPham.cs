using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class SanPham
{
    public int MaSanPham { get; set; }

    public string TenSanPham { get; set; } = null!;

    public string? MoTa { get; set; }

    public decimal Gia { get; set; }

    public string? HinhAnh { get; set; }

    public int? MaDanhMuc { get; set; }

    public int? MaAdmin { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = new List<DanhGiaSanPham>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual Admin? MaAdminNavigation { get; set; }

    public virtual DanhMucSanPham? MaDanhMucNavigation { get; set; }

    public virtual ICollection<SizeSanPham> SizeSanPhams { get; set; } = new List<SizeSanPham>();
}
