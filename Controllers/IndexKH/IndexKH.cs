using Microsoft.AspNetCore.Mvc;
using WEB_DO_THE_THAO.Models;

namespace WEB_DO_THE_THAO.Controllers.IndexKH
{
    public class IndexKH : Controller
    {
        private readonly Cua_hang_the_thao_tungtitContext _context;

        public IndexKH(Cua_hang_the_thao_tungtitContext context)
        {
            _context = context;
        }

        public IActionResult IndexMeNu()
        {
            var sanPhams = _context.SanPhams.OrderByDescending(s => s.NgayTao).Take(8).ToList();
            return View(sanPhams); 
        }

    }
}