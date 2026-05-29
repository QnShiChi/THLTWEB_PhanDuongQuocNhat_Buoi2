using Microsoft.AspNetCore.Mvc;
using WebBanHang_PhanDuongQuocNhat.Models.ViewModels;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var categories = (await _categoryRepository.GetAllAsync()).ToList();
            var validCategoryId = categoryId.HasValue && categories.Any(c => c.Id == categoryId.Value)
                ? categoryId
                : null;

            var products = validCategoryId.HasValue
                ? await _productRepository.GetByCategoryIdAsync(validCategoryId.Value)
                : await _productRepository.GetAllAsync();

            var model = new ProductIndexViewModel
            {
                Products = products,
                Categories = categories,
                SelectedCategoryId = validCategoryId
            };

            return View(model);
        }

        public async Task<IActionResult> Display(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            ViewBag.CategoryName = product.Category?.Name ?? "N/A";
            return View(product);
        }
    }
}
