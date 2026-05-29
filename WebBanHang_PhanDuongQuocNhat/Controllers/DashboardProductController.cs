using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    [Route("Dashboard/Products")]
    public class DashboardProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DashboardProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        [HttpGet("Add")]
        public async Task<IActionResult> Add()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Product product, List<IFormFile>? imageFiles)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(product);
            }

            var savedUrls = await SaveImagesAsync(imageFiles);
            if (savedUrls.Count > 0)
            {
                product.ImageUrl = savedUrls[0];
                product.Images = savedUrls.Select(url => new ProductImage { Url = url }).ToList();
            }

            await _productRepository.AddAsync(product);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Update/{id}")]
        public async Task<IActionResult> Update(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();
            return View(product);
        }

        [HttpPost("Update/{id}")]
        public async Task<IActionResult> Update(int id, Product product, List<IFormFile>? imageFiles)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(product);
            }

            var existingProduct = await _productRepository.GetByIdAsync(product.Id);
            if (existingProduct is null)
            {
                return NotFound();
            }

            product.ImageUrl = existingProduct.ImageUrl;
            product.Images = existingProduct.Images?.ToList() ?? new List<ProductImage>();

            var savedUrls = await SaveImagesAsync(imageFiles);
            if (savedUrls.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(product.ImageUrl))
                {
                    product.ImageUrl = savedUrls[0];
                }

                product.Images.AddRange(savedUrls.Select(url => new ProductImage
                {
                    ProductId = product.Id,
                    Url = url
                }));
            }

            await _productRepository.UpdateAsync(product);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<string>> SaveImagesAsync(List<IFormFile>? imageFiles)
        {
            var savedUrls = new List<string>();
            if (imageFiles is null || imageFiles.Count == 0)
            {
                return savedUrls;
            }

            var webRootPath = _webHostEnvironment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
            }

            var imagesFolder = Path.Combine(webRootPath, "images");
            Directory.CreateDirectory(imagesFolder);

            foreach (var imageFile in imageFiles.Where(f => f is not null && f.Length > 0))
            {
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                var filePath = Path.Combine(imagesFolder, fileName);

                await using var stream = System.IO.File.Create(filePath);
                await imageFile.CopyToAsync(stream);

                savedUrls.Add($"/images/{fileName}");
            }

            return savedUrls;
        }
    }
}
