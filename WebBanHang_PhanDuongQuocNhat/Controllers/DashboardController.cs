using Microsoft.AspNetCore.Mvc;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    [Route("Dashboard")]
    public class DashboardController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
