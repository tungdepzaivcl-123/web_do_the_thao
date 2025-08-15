using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System;
using WEB_DO_THE_THAO.Models;

namespace WEB_DO_THE_THAO.Controllers
{
    public class CartController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public CartController(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int? maNguoiDung = HttpContext.Session.GetInt32("MaNguoiDung");
            if (maNguoiDung == null)
            {
                return RedirectToAction("LoginRegister", "Auth");
            }
                
            var gioHang = _context.GioHangs
                .Where(g => g.MaNguoiDung == maNguoiDung)
                .Include(g => g.MaSanPhamNavigation)
                .Include(g => g.MaSizeNavigation)
                .ToList();
            ViewBag.PhuongThucThanhToans = _context.PhuongThucThanhToans.ToList();

            return View(gioHang);
        }

        [HttpPost]
        public IActionResult AddToCartAjax(int maSanPham)
        {
            int? maNguoiDung = HttpContext.Session.GetInt32("MaNguoiDung");
            if (maNguoiDung == null)
            {
                return Json(new { success = false, message = "Bạn cần đăng nhập để thêm vào giỏ hàng." });
            }

            var sanPham = _context.SanPhams.Find(maSanPham);
            if (sanPham == null)
                return Json(new { success = false, message = "Sản phẩm không tồn tại." });

            var sizeMacDinh = _context.Sizes.FirstOrDefault();
            if (sizeMacDinh == null)
                return Json(new { success = false, message = "Không có size mặc định khả dụng." });

            int maSize = sizeMacDinh.MaSize;

            var gioHangItem = _context.GioHangs.FirstOrDefault(g =>
                g.MaNguoiDung == maNguoiDung &&
                g.MaSanPham == maSanPham &&
                g.MaSize == maSize);

            if (gioHangItem != null)
            {
                gioHangItem.SoLuong = (gioHangItem.SoLuong ?? 0) + 1;
            }
            else
            {
                gioHangItem = new GioHang
                {
                    MaNguoiDung = maNguoiDung,
                    MaSanPham = maSanPham,
                    MaSize = maSize,
                    SoLuong = 1,
                    NgayThem = DateTime.Now
                };

                _context.GioHangs.Add(gioHangItem);
            }

            _context.SaveChanges();

            int tongSoLuong = _context.GioHangs
                .Where(x => x.MaNguoiDung == maNguoiDung)
                .Sum(x => x.SoLuong ?? 0);

            return Json(new
            {
                success = true,
                message = "🛒 Đã thêm vào giỏ hàng!",
                cartCount = tongSoLuong
            });
        }


        public IActionResult XoaKhoiGio(int id)
        {
            var item = _context.GioHangs.Find(id);
            if (item != null)
            {
                _context.GioHangs.Remove(item);
                _context.SaveChanges();
            }
            TempData["Message"] = "Đã xoá sản phẩm khỏi giỏ.";
            return RedirectToAction("Index");
        }


        //  Xác nhận đơn hàng
        public IActionResult XacNhan(int id)
        {
            var donHang = _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null) return NotFound();

            return View(donHang);
        }
        [HttpPost]
        public IActionResult CapNhatSoLuong(int id, int soLuongMoi)
        {
            var item = _context.GioHangs.Find(id);
            if (item == null) return NotFound();
                
            if (soLuongMoi <= 0)
            {
                _context.GioHangs.Remove(item);
            }
            else
            {
                item.SoLuong = soLuongMoi;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult DatHang(string HoTen, string SoDienThoai, string DiaChi, int MaPhuongThuc)
        {
            int? maNguoiDung = HttpContext.Session.GetInt32("MaNguoiDung");

            if (maNguoiDung == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để đặt hàng.";
                return RedirectToAction("DangNhap", "NguoiDung");
            }

            // Lấy giỏ hàng
            var gioHang = _context.GioHangs
                .Where(x => x.MaNguoiDung == maNguoiDung)
                .Include(x => x.MaSanPhamNavigation)
                .ToList();

            if (!gioHang.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            // Tính tổng tiền
            var tongTien = gioHang.Sum(x => (x.SoLuong ?? 1) * (x.MaSanPhamNavigation?.Gia ?? 0));

            // 1. Lưu địa chỉ giao hàng
            var diaChiMoi = new DiaChiGiaoHang
            {
                MaNguoiDung = maNguoiDung,
                DiaChi = DiaChi,
                PhuongXa = "",   // bạn có thể cho người dùng nhập nếu muốn
                QuanHuyen = "",
                TinhThanh = "",
                GhiChu = "Địa chỉ được thêm khi đặt hàng"
            };
            _context.DiaChiGiaoHangs.Add(diaChiMoi);
            _context.SaveChanges();

            // 2. Tạo đơn hàng
            var donHang = new DonHang
            {
                MaNguoiDung = maNguoiDung,
                MaPhuongThuc = MaPhuongThuc,
                NgayDat = DateTime.Now,
                TrangThai = "Chờ xác nhận",
                DaThanhToan = false,
                TongTien = tongTien,
                // Không có HoTen ở đây vì DonHang không chứa thuộc tính HoTen
            };

            try
            {
                _context.DonHangs.Add(donHang);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi lưu đơn hàng: " + ex.Message;
                return RedirectToAction("Index");
            }

            // 3. Thêm chi tiết đơn hàng
            foreach (var item in gioHang)
            {
                var ct = new ChiTietDonHang
                {
                    MaDonHang = donHang.MaDonHang,
                    MaSanPham = item.MaSanPham,
                    MaSize = item.MaSize,
                    SoLuong = item.SoLuong ?? 1,
                    DonGia = item.MaSanPhamNavigation?.Gia ?? 0
                };
                _context.ChiTietDonHangs.Add(ct);
            }

            // 4. Lưu lịch sử trạng thái đơn hàng
            var lichSu = new LichSuTrangThaiDonHang
            {
                MaDonHang = donHang.MaDonHang,
                TrangThaiCu = null,
                TrangThaiMoi = "Chờ xác nhận",
                ThoiGian = DateTime.Now,
                GhiChu = "Đặt hàng thành công"
            };
            _context.LichSuTrangThaiDonHangs.Add(lichSu);

            // 5. Xóa giỏ hàng
            _context.GioHangs.RemoveRange(gioHang);

            _context.SaveChanges();

            TempData["Success"] = "Đặt hàng thành công!";
            return RedirectToAction("Index", "Cart");
        }
    } 
}
    