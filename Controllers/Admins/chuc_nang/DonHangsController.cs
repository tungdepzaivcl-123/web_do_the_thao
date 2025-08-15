using WEB_DO_THE_THAO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WEB_DO_THE_THAO.Controllers
{
    public class DonHangsController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public DonHangsController(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        // ✅ GET: Hiển thị danh sách đơn hàng chờ duyệt
        [HttpGet]
        public IActionResult DuyetDon()
        {
            var danhSachDon = _context.DonHangs
                .Where(d => d.TrangThai == "Chờ duyệt" || d.TrangThai == "Chờ xác nhận")
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Include(d => d.MaPhuongThucNavigation)
                .OrderByDescending(d => d.NgayDat)
                .ToList();

            return View("DuyetDon", danhSachDon);
        }

        // ✅ POST: Duyệt đơn hàng
        [HttpPost]
        public IActionResult DuyetThanhCong(int id)
        {
            var don = _context.DonHangs.FirstOrDefault(d => d.MaDonHang == id);
            if (don == null)
            {
                return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
            }

            var trangThaiCu = don.TrangThai;
            don.TrangThai = "Đã duyệt";

            var lichSu = new LichSuTrangThaiDonHang
            {
                MaDonHang = don.MaDonHang,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = "Đã duyệt",
                ThoiGian = DateTime.Now,
                GhiChu = $"Đơn hàng #{id} đã được duyệt lúc {DateTime.Now:HH:mm dd/MM/yyyy}"
            };

            _context.LichSuTrangThaiDonHangs.Add(lichSu);
            _context.SaveChanges();

            return Json(new { success = true, message = $"✔️ Đơn hàng #{id} đã được duyệt thành công." });
        }


        // ✅ POST: Từ chối đơn hàng
        [HttpPost]
        public IActionResult TuChoi(int id)
        {
            var don = _context.DonHangs.FirstOrDefault(d => d.MaDonHang == id);
            if (don == null)
            {
                TempData["Error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("DuyetDon");
            }

            var trangThaiCu = don.TrangThai;
            don.TrangThai = "Đã từ chối";

            // Thêm lịch sử từ chối đơn
            var lichSu = new LichSuTrangThaiDonHang
            {
                MaDonHang = don.MaDonHang,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = don.TrangThai,
                ThoiGian = DateTime.Now,
                GhiChu = $"❌ Đơn hàng #{don.MaDonHang} đã bị từ chối bởi admin lúc {DateTime.Now:HH:mm dd/MM/yyyy}"
            };

            _context.LichSuTrangThaiDonHangs.Add(lichSu);
            _context.SaveChanges();

            TempData["Success"] = $"❌ Đã từ chối đơn hàng #{don.MaDonHang}.";
            return RedirectToAction("DuyetDon");
        }
    }
}
