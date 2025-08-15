using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class DanhMucSanPham
{
    public int MaDanhMuc { get; set; }

    public string TenDanhMuc { get; set; } = null!;

    public string? MoTa { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
