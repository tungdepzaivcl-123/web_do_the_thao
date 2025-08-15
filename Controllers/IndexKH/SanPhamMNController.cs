using Microsoft.AspNetCore.Mvc;
using WEB_DO_THE_THAO.Models;
using System.Linq;

namespace WEB_DO_THE_THAO.Controllers
{
    public class SanPhamMNController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public SanPhamMNController(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        // Hiển thị tất cả sản phẩm
        public IActionResult Index()
        {
            var danhSachSanPham = _context.SanPhams
                .Where(sp => sp.MaDanhMucNavigation != null)
                .ToList();

            return View(danhSachSanPham); // Views/SanPhamMN/Index.cshtml
        }

        // Lọc theo loại (gọi qua Ajax)
        [HttpGet]
        public IActionResult SanPhamTheoLoai(string loai)
        {
            var spTheoLoai = _context.SanPhams
                .Where(sp => sp.MaDanhMucNavigation.TenDanhMuc == loai || string.IsNullOrEmpty(loai))
                .ToList();

            return PartialView("_SanPhamCards", spTheoLoai); // ✅ phải là PartialView
        }

    }
}
