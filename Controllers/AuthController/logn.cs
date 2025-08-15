using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

using WEB_DO_THE_THAO.Models;

namespace WEB_DO_THE_THAO.Controllers.AuthController
{
    public class AuthController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public AuthController(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult LoginRegister()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangKy(NguoiDung model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra email trùng
                bool emailTonTai = _context.NguoiDungs.Any(x => x.Email == model.Email);
                if (emailTonTai)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng.");
                    ViewBag.Panel = "right-panel-active"; // Giữ nguyên form đăng ký
                    return View("LoginRegister", model);
                }

                // Kiểm tra SĐT trùng
                bool sdtTonTai = _context.NguoiDungs.Any(x => x.SoDienThoai == model.SoDienThoai);
                if (sdtTonTai)
                {
                    ModelState.AddModelError("SoDienThoai", "Số điện thoại đã được sử dụng.");
                    ViewBag.Panel = "right-panel-active"; // Giữ nguyên form đăng ký
                    return View("LoginRegister", model);
                }

                // Mã hóa mật khẩu và lưu DB
                model.MatKhau = MaHoaMatKhau(model.MatKhau);
                _context.NguoiDungs.Add(model);
                _context.SaveChanges();

                // Trả về form đăng nhập với thông báo
                ViewBag.ThongBao = "Đăng ký thành công. Vui lòng đăng nhập.";
                ViewBag.Panel = ""; // Chuyển sang form đăng nhập
                return View("LoginRegister");
            }

            // Nếu dữ liệu không hợp lệ, giữ nguyên form đăng ký
            ViewBag.Panel = "right-panel-active";
            return View("LoginRegister", model);
        }

        [HttpPost]
        public IActionResult DangNhap(string email, string matKhau)
        {
            string mkMaHoa = MaHoaMatKhau(matKhau);
            var user = _context.NguoiDungs.FirstOrDefault(u => u.Email == email && u.MatKhau == mkMaHoa);

            if (user != null)
            {
                HttpContext.Session.SetInt32("MaNguoiDung", user.MaNguoiDung);
                HttpContext.Session.SetString("TenNguoiDung", user.HoTen);
                return RedirectToAction("IndexMeNu", "IndexKH");

            }

            ViewBag.ThongBao = "Đăng nhập thất bại. Vui lòng kiểm tra lại thông tin.";
            ViewBag.Panel = ""; // Hiển thị lại form đăng nhập
            return View("LoginRegister"); // 🔥 QUAN TRỌNG: trả về đúng View đăng nhập
        }


        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            TempData["ThongBao"] = "Đăng xuất thành công!";
            return RedirectToAction("LoginRegister");
        }

        //  MÃ HÓA MẬT KHẨU 
        private string MaHoaMatKhau(string matKhau)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
