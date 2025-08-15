using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WEB_DO_THE_THAO.Models;

public partial class NguoiDung
{
    public int MaNguoiDung { get; set; }

    [Required(ErrorMessage = "Họ tên không được để trống")]
    public string? HoTen { get; set; }

    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Số điện thoại không được để trống")]
    public string SoDienThoai { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    public string MatKhau { get; set; } = null!;

    public DateTime? NgayTao { get; set; }

    [DataType(DataType.Date)]
    public DateTime? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = new List<DanhGiaSanPham>();
    public virtual ICollection<DatLaiMatKhau> DatLaiMatKhaus { get; set; } = new List<DatLaiMatKhau>();
    public virtual ICollection<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; } = new List<DiaChiGiaoHang>();
    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();
}
