using Microsoft.AspNetCore.Mvc;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    [Route("Dashboard/Banners")]
    public class DashboardBannerController : Controller
    {
        private readonly IBannerRepository _bannerRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DashboardBannerController(
            IBannerRepository bannerRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _bannerRepository = bannerRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var banners = await _bannerRepository.GetAllAsync();
            return View(banners);
        }

        [HttpGet("Add")]
        public IActionResult Add()
        {
            return View(new Banner { IsActive = true });
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Banner banner, IFormFile? imageFile)
        {
            if (imageFile is null || imageFile.Length == 0)
            {
                ModelState.AddModelError("imageFile", "Banner image is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(banner);
            }

            banner.ImageUrl = await SaveImageAsync(imageFile, banner.ImageUrl);
            await _bannerRepository.AddAsync(banner);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Update/{id}")]
        public async Task<IActionResult> Update(int id)
        {
            var banner = await _bannerRepository.GetByIdAsync(id);
            if (banner is null)
            {
                return NotFound();
            }

            return View(banner);
        }

        [HttpPost("Update/{id}")]
        public async Task<IActionResult> Update(int id, Banner banner, IFormFile? imageFile)
        {
            if (id != banner.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(banner);
            }

            var existingBanner = await _bannerRepository.GetByIdAsync(id);
            if (existingBanner is null)
            {
                return NotFound();
            }

            banner.ImageUrl = await SaveImageAsync(imageFile, existingBanner.ImageUrl);
            await _bannerRepository.UpdateAsync(banner);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var banner = await _bannerRepository.GetByIdAsync(id);
            if (banner is null)
            {
                return NotFound();
            }

            return View(banner);
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bannerRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImageAsync(IFormFile? imageFile, string? existingImageUrl)
        {
            if (imageFile is null || imageFile.Length == 0)
            {
                return existingImageUrl ?? string.Empty;
            }

            var webRootPath = _webHostEnvironment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
            }

            var imagesFolder = Path.Combine(webRootPath, "images");
            Directory.CreateDirectory(imagesFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(imagesFolder, fileName);

            await using var stream = System.IO.File.Create(filePath);
            await imageFile.CopyToAsync(stream);

            return $"/images/{fileName}";
        }
    }
}
