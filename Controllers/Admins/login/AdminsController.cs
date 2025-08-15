using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using WEB_DO_THE_THAO.Models;

namespace WEB_DO_THE_THAO.Controllers.AuthController
{
    public class AdminsController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public AdminsController(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        // GET: Admins/DangNhapAdmin
        [HttpGet]
        public IActionResult DangNhapAdmin()
        {
            return View();
        }

        // POST: Admins/DangNhapAdmin
        [HttpPost]
        public IActionResult DangNhapAdmin(string tenDangNhap, string matKhau)
        {
            var admin = _context.Admins
                .FirstOrDefault(x => x.TenDangNhap == tenDangNhap && x.MatKhau == matKhau);

            if (admin != null)
            {
                HttpContext.Session.SetInt32("MaAdmin", admin.MaAdmin);
                HttpContext.Session.SetString("TenAdmin", admin.TenDangNhap);
                return RedirectToAction("Dashboard");
            }

            ViewBag.Loi = "Sai tên đăng nhập hoặc mật khẩu.";
            return View();
        }

        // GET: Admins/Dashboard
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetInt32("MaAdmin") == null)
                return RedirectToAction("DangNhapAdmin");

            return View();
        }

        // GET: Admins/DangXuat
        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhapAdmin");
        }
    }
}
