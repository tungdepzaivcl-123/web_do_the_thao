using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEB_DO_THE_THAO.Models;
using System.Linq;
namespace WEB_DO_THE_THAO.Models.ViewModels
{
    public class LichSuMuaHangController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public LichSuMuaHangController(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        public IActionResult LichSuMuaHang()
        {
            int? maNguoiDung = HttpContext.Session.GetInt32("MaNguoiDung");

            if (maNguoiDung == null)
            {
                return RedirectToAction("LoginRegister", "Auth");
            }

            var donHangs = _context.DonHangs
                .Where(d => d.MaNguoiDung == maNguoiDung)
                .OrderByDescending(d => d.NgayDat)
                .ToList();

            var data = donHangs.Select(don => new
            {
                DonHang = don,
                LichSu = _context.LichSuTrangThaiDonHangs
                                .Where(ls => ls.MaDonHang == don.MaDonHang)
                                .OrderByDescending(ls => ls.ThoiGian)
                                .ToList(),
                SanPhams = _context.ChiTietDonHangs
                                .Where(ct => ct.MaDonHang == don.MaDonHang)
                                .Include(ct => ct.MaSanPhamNavigation)
                                .Select(ct => ct.MaSanPhamNavigation!)
                                .ToList(),
                DanhGias = _context.DanhGiaSanPhams
                                .Where(dg => dg.MaNguoiDung == maNguoiDung)
                                .ToList()
            }).ToList<dynamic>();

            return View(data);
        }
                // Dành cho form submit truyền thống
        [HttpPost]
        public IActionResult DanhGiaSanPham(int maSanPham, int soSao, string noiDung)
        {
            var maNguoiDung = HttpContext.Session.GetInt32("MaNguoiDung");
            if (maNguoiDung == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để đánh giá.";
                return RedirectToAction("LichSuMuaHang");
            }

            // Kiểm tra sản phẩm đã mua và đơn hàng đã được duyệt
            var donHang = _context.ChiTietDonHangs
                .Include(ct => ct.MaDonHangNavigation)
                .Where(ct => ct.MaSanPham == maSanPham && ct.MaDonHangNavigation.MaNguoiDung == maNguoiDung)
                .Select(ct => ct.MaDonHangNavigation)
                .FirstOrDefault();

            if (donHang == null)
            {
                TempData["Error"] = "❌ Không tìm thấy đơn hàng hợp lệ để đánh giá.";
                return RedirectToAction("LichSuMuaHang");
            }

            if (donHang.TrangThai != "Đã giao" && donHang.TrangThai != "Đã duyệt")
            {
                TempData["Error"] = "⚠️ Đơn hàng phải được duyệt hoặc đã giao mới đánh giá.";
                return RedirectToAction("LichSuMuaHang");
            }

            var daDanhGia = _context.DanhGiaSanPhams
                .Any(d => d.MaNguoiDung == maNguoiDung && d.MaSanPham == maSanPham);

            if (daDanhGia)
            {
                TempData["Error"] = "⚠️ Bạn đã đánh giá sản phẩm này rồi.";
                return RedirectToAction("LichSuMuaHang");
            }

            try
            {
                var danhGia = new DanhGiaSanPham
                {
                    MaNguoiDung = maNguoiDung,
                    MaSanPham = maSanPham,
                    SoSao = soSao,
                    NoiDung = noiDung,
                    NgayDanhGia = DateTime.Now
                };

                _context.DanhGiaSanPhams.Add(danhGia);
                _context.SaveChanges();

                TempData["Success"] = "🎉 Cảm ơn bạn đã đánh giá!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "💥 Lỗi khi gửi đánh giá: " + ex.Message;
            }

            return RedirectToAction("LichSuMuaHang");
        }



        // Dành cho AJAX fetch hoặc JS gửi đánh giá
        [HttpPost]
        public IActionResult GuiDanhGia(int maSanPham, int soSao, string? noiDung)
        {
            var maNguoiDung = HttpContext.Session.GetInt32("MaNguoiDung");

            if (maNguoiDung == null)
            {
                return Json(new { success = false, message = "❌ Bạn cần đăng nhập để đánh giá." });
            }

            // Kiểm tra người dùng đã từng mua sản phẩm này chưa
            var donHang = (from ct in _context.ChiTietDonHangs
                           join dh in _context.DonHangs on ct.MaDonHang equals dh.MaDonHang
                           where ct.MaSanPham == maSanPham && dh.MaNguoiDung == maNguoiDung
                           select dh).FirstOrDefault();
            if (donHang == null)
            {
                return Json(new { success = false, message = "⚠️ Bạn chỉ có thể đánh giá sản phẩm đã mua." });
            }

            // ✅ Kiểm tra trạng thái đơn hàng trước khi cho phép đánh giá
            if (donHang.TrangThai != "Đã giao" && donHang.TrangThai != "Đã duyệt")
            {
                return Json(new { success = false, message = "⚠️ Chỉ có thể đánh giá khi đơn hàng đã được duyệt hoặc giao." });
            }

            // Kiểm tra đã đánh giá chưa
            var daDanhGia = _context.DanhGiaSanPhams
                .FirstOrDefault(d => d.MaNguoiDung == maNguoiDung && d.MaSanPham == maSanPham);

            if (daDanhGia != null)
            {
                return Json(new { success = false, message = "⚠️ Bạn đã đánh giá sản phẩm này rồi." });
            }

            try
            {
                var danhGia = new DanhGiaSanPham
                {
                    MaSanPham = maSanPham,
                    MaNguoiDung = maNguoiDung,
                    SoSao = soSao,
                    NoiDung = noiDung,
                    NgayDanhGia = DateTime.Now
                };

                _context.DanhGiaSanPhams.Add(danhGia);
                _context.SaveChanges();

                return Json(new { success = true, message = "🎉 Cảm ơn bạn đã đánh giá!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "💥 Lỗi khi lưu đánh giá: " + ex.Message });
            }
        }
    }

}