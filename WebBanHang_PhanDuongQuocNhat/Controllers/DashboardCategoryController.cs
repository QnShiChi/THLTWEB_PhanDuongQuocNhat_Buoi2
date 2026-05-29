using Microsoft.AspNetCore.Mvc;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    [Route("Dashboard/Categories")]
    public class DashboardCategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DashboardCategoryController(
            ICategoryRepository categoryRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        [HttpGet("Add")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Category category, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            category.ImageUrl = await SaveImageAsync(imageFile, category.ImageUrl);
            await _categoryRepository.AddAsync(category);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Update/{id}")]
        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost("Update/{id}")]
        public async Task<IActionResult> Update(int id, Category category, IFormFile? imageFile)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var existingCategory = await _categoryRepository.GetByIdAsync(category.Id);
            if (existingCategory is null)
            {
                return NotFound();
            }

            category.ImageUrl = await SaveImageAsync(imageFile, existingCategory.ImageUrl);
            await _categoryRepository.UpdateAsync(category);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            if (await _categoryRepository.HasProductsAsync(id))
            {
                ModelState.AddModelError(string.Empty, "Category đang có sản phẩm, không thể xóa");
                return View("Delete", category);
            }

            await _categoryRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<string?> SaveImageAsync(IFormFile? imageFile, string? existingImageUrl)
        {
            if (imageFile is null || imageFile.Length == 0)
            {
                return existingImageUrl;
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
