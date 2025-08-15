using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEB_DO_THE_THAO.Models;

namespace WEB_DO_THE_THAO.Controllers

{
    public class NguoiDungsController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public NguoiDungsController(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var list = _context.NguoiDungs.ToList();
            return View(list);
        }

        [HttpPost]
        public IActionResult Save(NguoiDung model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (model.MaNguoiDung == 0)
                    {
                        model.NgayTao = DateTime.Now;
                        _context.NguoiDungs.Add(model);
                        TempData["Success"] = "✔️ Thêm người dùng thành công!";
                    }
                    else
                    {
                        var existing = _context.NguoiDungs.Find(model.MaNguoiDung);
                        if (existing != null)
                        {
                            existing.HoTen = model.HoTen;
                            existing.Email = model.Email;
                            existing.SoDienThoai = model.SoDienThoai;
                            existing.GioiTinh = model.GioiTinh;
                            existing.NgaySinh = model.NgaySinh;

                            if (!string.IsNullOrEmpty(model.MatKhau))
                                existing.MatKhau = model.MatKhau;

                            TempData["Success"] = "✅ Cập nhật người dùng thành công!";
                        }
                    }

                    _context.SaveChanges();
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "❌ Lỗi: " + ex.Message;
                }
            }
            else
            {
                ViewBag.Error = "❌ Dữ liệu không hợp lệ: " +
                    string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            }

            var list = _context.NguoiDungs.ToList();
            return PartialView("Index", list); // để AJAX tải lại nội dung
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var user = _context.NguoiDungs.Find(id);
            if (user != null)
            {
                _context.NguoiDungs.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Chi tiết (tuỳ chọn)
        public IActionResult Details(int id)
        {
            var user = _context.NguoiDungs.FirstOrDefault(u => u.MaNguoiDung == id);
            return View(user);
        }
    }
}
