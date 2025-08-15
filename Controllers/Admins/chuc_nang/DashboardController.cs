using Microsoft.AspNetCore.Mvc;

namespace WEB_DO_THE_THAO.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult MENU()
        {
            var tenAdmin = HttpContext.Session.GetString("TenAdmin");
            if (string.IsNullOrEmpty(tenAdmin))
            {
                return RedirectToAction("DangNhapAdmin", "Admins");
            }

            return View(); 
        }
    }
}
