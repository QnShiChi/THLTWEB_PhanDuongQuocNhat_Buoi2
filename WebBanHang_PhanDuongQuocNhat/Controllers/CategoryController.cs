using Microsoft.AspNetCore.Mvc;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CategoryController(
            ICategoryRepository categoryRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var categories = _categoryRepository.GetAllCategories();
            return View(categories);
        }

        public IActionResult Display(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Category category, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            category.ImageUrl = await SaveImageAsync(imageFile, category.ImageUrl);
            _categoryRepository.Add(category);
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Category category, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var existingCategory = _categoryRepository.GetById(category.Id);
            if (existingCategory == null)
            {
                return NotFound();
            }

            category.ImageUrl = await SaveImageAsync(imageFile, existingCategory.ImageUrl);
            _categoryRepository.Update(category);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        public IActionResult DeleteConfirmed(int id)
        {
            _categoryRepository.Delete(id);
            return RedirectToAction("Index");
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
