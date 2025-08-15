using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WEB_DO_THE_THAO.Models;
namespace WEB_DO_THE_THAO.Controllers
{
    public class SanPhamsController : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;
        private readonly IWebHostEnvironment _env;

        public SanPhamsController(Cua_hang_the_thao_tungtitContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Danh sách + Form Thêm
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.DanhMucList = _context.DanhMucSanPhams
                .Select(dm => new SelectListItem
                {
                    Value = dm.MaDanhMuc.ToString(),
                    Text = dm.TenDanhMuc
                }).ToList();

            ViewBag.SizeList = _context.Sizes
                .Select(s => new SelectListItem
                {
                    Value = s.MaSize.ToString(),
                    Text = s.TenSize
                }).ToList();

            var list = _context.SanPhams
                .Include(sp => sp.MaDanhMucNavigation)
                .Include(sp => sp.SizeSanPhams)
                .ThenInclude(ssp => ssp.MaSizeNavigation)
                .ToList();

            return View(list);
        }

        [HttpPost]
        public IActionResult Create(SanPham sanPham, List<int> selectedSizes, IFormFile? HinhAnh)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Lỗi dữ liệu nhập vào!";
                    return RedirectToAction("Index");
                }

                // Xử lý ảnh nếu có
                string? fileName = null;
                if (HinhAnh != null && HinhAnh.Length > 0)
                {
                    var folderPath = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(HinhAnh.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    HinhAnh.CopyTo(stream);
                }

                sanPham.HinhAnh = fileName;
                sanPham.NgayTao = DateTime.Now;
                sanPham.MaAdmin = 1; // Tạm gán admin cứng, có thể lấy từ Session nếu cần

                _context.SanPhams.Add(sanPham);
                _context.SaveChanges(); // Lưu lần 1 để lấy MaSanPham

                // Gán size nếu có
                if (selectedSizes != null && selectedSizes.Any())
                {
                    foreach (var sizeId in selectedSizes)
                    {
                        var sizeSanPham = new SizeSanPham
                        {
                            MaSanPham = sanPham.MaSanPham,
                            MaSize = sizeId,
                            SoLuong = 0
                        };
                        _context.SizeSanPhams.Add(sizeSanPham);
                    }
                    _context.SaveChanges(); // Lưu size sản phẩm
                }

                TempData["Success"] = "🎉 Thêm sản phẩm thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi hệ thống khi thêm sản phẩm: " + ex.Message;
                return RedirectToAction("Index");
            }

        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var sp = _context.SanPhams.Find(id);
                if (sp == null)
                {
                    TempData["Error"] = "Không tìm thấy sản phẩm để xóa!";
                    return RedirectToAction("Index");
                }

                // Xóa các bản ghi Size liên quan
                var relatedSizes = _context.SizeSanPhams.Where(s => s.MaSanPham == id).ToList();
                _context.SizeSanPhams.RemoveRange(relatedSizes);

                // Xóa ảnh nếu có
                if (!string.IsNullOrEmpty(sp.HinhAnh))
                {
                    var imgPath = Path.Combine(_env.WebRootPath, "images", sp.HinhAnh);
                    if (System.IO.File.Exists(imgPath))
                        System.IO.File.Delete(imgPath);
                }

                _context.SanPhams.Remove(sp);
                _context.SaveChanges();

                TempData["Success"] = "🗑️ Xóa sản phẩm thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi xóa sản phẩm: " + ex.Message;
            }

            return RedirectToAction("Index");
        }


    }
}