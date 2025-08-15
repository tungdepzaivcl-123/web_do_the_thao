using System;
using System.Collections.Generic;

namespace WEB_DO_THE_THAO.Models;

public partial class DatLaiMatKhau
{
    public int MaToken { get; set; }

    public int? MaNguoiDung { get; set; }

    public string? MaXacNhan { get; set; }

    public DateTime? ThoiHan { get; set; }

    public bool? DaSuDung { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}
