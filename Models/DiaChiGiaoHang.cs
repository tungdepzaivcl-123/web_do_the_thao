using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class DiaChiGiaoHang
{
    public int MaDiaChi { get; set; }

    public int? MaNguoiDung { get; set; }

    public string? DiaChi { get; set; }

    public string? PhuongXa { get; set; }

    public string? QuanHuyen { get; set; }

    public string? TinhThanh { get; set; }

    public string? GhiChu { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}
