using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Models.ViewModels;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductRepository _productRepository;
        private readonly IBannerRepository _bannerRepository;

        public HomeController(
            ILogger<HomeController> logger,
            IProductRepository productRepository,
            IBannerRepository bannerRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
            _bannerRepository = bannerRepository;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeIndexViewModel
            {
                Products = await _productRepository.GetAllAsync(),
                Banners = await _bannerRepository.GetActiveAsync()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
