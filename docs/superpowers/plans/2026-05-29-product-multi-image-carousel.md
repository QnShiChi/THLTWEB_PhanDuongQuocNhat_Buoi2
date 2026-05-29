# Product Multi-Image Upload And Carousel Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add multiple-image upload support for products and render those images as a Bootstrap carousel on the product detail page while preserving the existing product list and main-image behavior.

**Architecture:** Keep `Product.ImageUrl` as the primary thumbnail field and use `ProductImages` as the gallery source for multiple images. Extend the current EF-backed product flow so `Add` and `Update` can append gallery images, then update `Display` to render a carousel with fallback to legacy single-image data.

**Tech Stack:** ASP.NET Core MVC, Entity Framework Core 8, SQL Server, Razor Views, Bootstrap carousel, xUnit, Moq

---

## File Structure

**Existing files to modify**

- `WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`
- `WebBanHang_PhanDuongQuocNhat/Views/Product/Add.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Product/Update.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Product/Display.cshtml`

**Existing files to read during implementation**

- `WebBanHang_PhanDuongQuocNhat/Models/Product.cs`
- `WebBanHang_PhanDuongQuocNhat/Models/ProductImage.cs`
- `WebBanHang_PhanDuongQuocNhat/Models/ApplicationDbContext.cs`
- `WebBanHang_PhanDuongQuocNhat/Migrations/20260529065451_InitialCreate.cs`

**New files to create**

- `WebBanHang_PhanDuongQuocNhat.Tests/Repository/ProductImageRepositoryTests.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/Controllers/ProductMultiImageControllerTests.cs`

This work stays within the existing product flow. No new entity types or separate service layer are introduced.

### Task 1: Extend Repository Coverage For Product Galleries

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs`
- Create: `WebBanHang_PhanDuongQuocNhat.Tests/Repository/ProductImageRepositoryTests.cs`

- [ ] **Step 1: Write the failing repository tests**

Create `ProductImageRepositoryTests.cs`:

```csharp
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;
using WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Repository;

public class ProductImageRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_Loads_Product_Gallery()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var category = new Category { Name = "Phones" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = category.Id,
            ImageUrl = "/images/main.png",
            Images = new List<ProductImage>
            {
                new ProductImage { Url = "/images/main.png" },
                new ProductImage { Url = "/images/alt.png" }
            }
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var repository = new EFProductRepository(context);

        var saved = await repository.GetByIdAsync(product.Id);

        Assert.NotNull(saved);
        Assert.NotNull(saved!.Images);
        Assert.Equal(2, saved.Images!.Count);
    }

    [Fact]
    public async Task UpdateAsync_Persists_Appended_Product_Images()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var category = new Category { Name = "Laptops" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "XPS",
            Price = 1200,
            Description = "Ultrabook",
            CategoryId = category.Id,
            ImageUrl = "/images/original.png"
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        context.ProductImages.Add(new ProductImage
        {
            ProductId = product.Id,
            Url = "/images/original.png"
        });
        await context.SaveChangesAsync();

        var repository = new EFProductRepository(context);
        product.Images = new List<ProductImage>
        {
            new ProductImage { ProductId = product.Id, Url = "/images/original.png" },
            new ProductImage { ProductId = product.Id, Url = "/images/new.png" }
        };

        await repository.UpdateAsync(product);

        var updated = await repository.GetByIdAsync(product.Id);
        Assert.NotNull(updated);
        Assert.NotNull(updated!.Images);
        Assert.Equal(2, updated.Images!.Count);
    }
}
```

- [ ] **Step 2: Run the repository tests to verify they fail**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter ProductImageRepositoryTests`

Expected: FAIL because `EFProductRepository.GetByIdAsync()` does not yet include `Images`, and `UpdateAsync()` does not handle appending gallery rows safely.

- [ ] **Step 3: Write the minimal repository implementation**

Update `EFProductRepository.cs` to:

```csharp
using Microsoft.EntityFrameworkCore;
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public class EFProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public EFProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            var existingProduct = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == product.Id);

            if (existingProduct is null)
            {
                return;
            }

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Description = product.Description;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.ImageUrl = product.ImageUrl;

            if (product.Images is not null && product.Images.Count > 0)
            {
                var existingUrls = existingProduct.Images?
                    .Select(i => i.Url)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase)
                    ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var image in product.Images)
                {
                    if (!existingUrls.Contains(image.Url))
                    {
                        existingProduct.Images ??= new List<ProductImage>();
                        existingProduct.Images.Add(new ProductImage
                        {
                            Url = image.Url,
                            ProductId = existingProduct.Id
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                return;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
```

- [ ] **Step 4: Run the repository tests to verify they pass**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter ProductImageRepositoryTests`

Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs WebBanHang_PhanDuongQuocNhat.Tests/Repository/ProductImageRepositoryTests.cs
git commit -m "feat: load and persist product galleries"
```

### Task 2: Add Multi-Image Upload To ProductController

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`
- Create: `WebBanHang_PhanDuongQuocNhat.Tests/Controllers/ProductMultiImageControllerTests.cs`

- [ ] **Step 1: Write the failing controller tests**

Create `ProductMultiImageControllerTests.cs`:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class ProductMultiImageControllerTests
{
    [Fact]
    public async Task Add_With_Multiple_Images_Sets_Main_Image_And_Gallery()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Category { Id = 1, Name = "Phones" } });

        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(e => e.WebRootPath).Returns(Path.GetTempPath());
        environment.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

        Product? captured = null;
        productRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => captured = p)
            .Returns(Task.CompletedTask);

        var controller = new ProductController(productRepository.Object, categoryRepository.Object, environment.Object);

        var files = new List<IFormFile>
        {
            BuildFile("main.jpg"),
            BuildFile("alt.jpg")
        };

        var result = await controller.Add(new Product
        {
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = 1
        }, files);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.NotNull(captured);
        Assert.False(string.IsNullOrWhiteSpace(captured!.ImageUrl));
        Assert.NotNull(captured.Images);
        Assert.Equal(2, captured.Images!.Count);
    }

    [Fact]
    public async Task Update_With_New_Images_Appends_To_Existing_Gallery()
    {
        var existing = new Product
        {
            Id = 10,
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = 1,
            ImageUrl = "/images/original.jpg",
            Images = new List<ProductImage>
            {
                new ProductImage { Id = 1, ProductId = 10, Url = "/images/original.jpg" }
            }
        };

        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(existing);
        productRepository.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Category { Id = 1, Name = "Phones" } });

        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(e => e.WebRootPath).Returns(Path.GetTempPath());
        environment.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

        Product? captured = null;
        productRepository.Setup(r => r.UpdateAsync(It.IsAny<Product>()))
            .Callback<Product>(p => captured = p)
            .Returns(Task.CompletedTask);

        var controller = new ProductController(productRepository.Object, categoryRepository.Object, environment.Object);

        var files = new List<IFormFile> { BuildFile("new.jpg") };

        var result = await controller.Update(new Product
        {
            Id = 10,
            Name = "Pixel 2",
            Price = 899,
            Description = "Updated",
            CategoryId = 1
        }, files);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.NotNull(captured);
        Assert.NotNull(captured!.Images);
        Assert.Equal(2, captured.Images!.Count);
    }

    private static IFormFile BuildFile(string name)
    {
        var bytes = Encoding.UTF8.GetBytes("fake-image");
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "imageFiles", name);
    }
}
```

- [ ] **Step 2: Run the controller tests to verify they fail**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter ProductMultiImageControllerTests`

Expected: FAIL because `ProductController` still accepts only one file and does not populate `Product.Images`.

- [ ] **Step 3: Write the minimal controller implementation**

Update `ProductController.cs` so:

- `Add` accepts `List<IFormFile>? imageFiles`
- `Update` accepts `List<IFormFile>? imageFiles`
- image saving is extracted into a helper that returns a list of saved URLs
- the first saved URL becomes `ImageUrl` when applicable
- `product.Images` is populated before calling repository methods

Use this implementation:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(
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

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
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

        public async Task<IActionResult> Add()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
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
                product.Images = savedUrls
                    .Select(url => new ProductImage { Url = url })
                    .ToList();
            }

            await _productRepository.AddAsync(product);
            return RedirectToAction("Index");
        }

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

        [HttpPost]
        public async Task<IActionResult> Update(Product product, List<IFormFile>? imageFiles)
        {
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
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productRepository.DeleteAsync(id);
            return RedirectToAction("Index");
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
```

- [ ] **Step 4: Run the controller tests to verify they pass**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter ProductMultiImageControllerTests`

Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs WebBanHang_PhanDuongQuocNhat.Tests/Controllers/ProductMultiImageControllerTests.cs
git commit -m "feat: support multi-image product uploads"
```

### Task 3: Update Add And Update Views For Multi-Image Upload

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Add.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Update.cshtml`

- [ ] **Step 1: Write the failing manual UI check**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS build, but manual inspection still shows single-file upload inputs in `Add` and `Update`.

- [ ] **Step 2: Update the product forms to accept multiple files**

Update `Views/Product/Add.cshtml`:

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.Product
@using Microsoft.AspNetCore.Mvc.Rendering
@{
    ViewData["Title"] = "Add Product";
}

<h1>Add Product</h1>

<form asp-action="Add" method="post" enctype="multipart/form-data">
    <div asp-validation-summary="All" class="text-danger"></div>

    <div class="form-group mb-3">
        <label asp-for="Name"></label>
        <input asp-for="Name" class="form-control" />
        <span asp-validation-for="Name" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label asp-for="Price"></label>
        <input asp-for="Price" class="form-control" />
        <span asp-validation-for="Price" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label asp-for="Description"></label>
        <textarea asp-for="Description" class="form-control" rows="4"></textarea>
        <span asp-validation-for="Description" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label asp-for="CategoryId">Category</label>
        <select asp-for="CategoryId" asp-items="ViewBag.Categories" class="form-control"></select>
        <span asp-validation-for="CategoryId" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label for="imageFiles">Product Images</label>
        <input type="file" id="imageFiles" name="imageFiles" class="form-control" accept="image/*" multiple />
    </div>

    <button type="submit" class="btn btn-primary">Add</button>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

Update `Views/Product/Update.cshtml`:

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.Product
@{
    ViewData["Title"] = "Edit Product";
}

<h2>Edit Product</h2>

<form asp-action="Update" method="post" enctype="multipart/form-data">
    <input type="hidden" asp-for="Id" />

    <div asp-validation-summary="All" class="text-danger"></div>

    <div class="form-group mb-3">
        <label asp-for="Name"></label>
        <input asp-for="Name" class="form-control" />
        <span asp-validation-for="Name" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label asp-for="Price"></label>
        <input asp-for="Price" class="form-control" />
        <span asp-validation-for="Price" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label asp-for="Description"></label>
        <textarea asp-for="Description" class="form-control" rows="4"></textarea>
        <span asp-validation-for="Description" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label asp-for="CategoryId">Category</label>
        <select asp-for="CategoryId" asp-items="ViewBag.Categories" class="form-control"></select>
        <span asp-validation-for="CategoryId" class="text-danger"></span>
    </div>

    @if (!string.IsNullOrWhiteSpace(Model.ImageUrl))
    {
        <div class="mb-3">
            <img src="@Model.ImageUrl" alt="@Model.Name" style="width: 120px; height: 120px; object-fit: cover;" class="rounded" />
        </div>
    }

    <div class="form-group mb-3">
        <label for="imageFiles">Add More Images</label>
        <input type="file" id="imageFiles" name="imageFiles" class="form-control" accept="image/*" multiple />
    </div>

    <button type="submit" class="btn btn-primary">Update</button>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

- [ ] **Step 3: Run application build verification**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS.

- [ ] **Step 4: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Views/Product/Add.cshtml WebBanHang_PhanDuongQuocNhat/Views/Product/Update.cshtml
git commit -m "feat: update product forms for multiple images"
```

### Task 4: Render Product Carousel With Legacy Fallback

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Display.cshtml`

- [ ] **Step 1: Write the failing manual UI check**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS build, but `Display.cshtml` still renders a single image and has no carousel behavior.

- [ ] **Step 2: Replace the single-image display with a Bootstrap carousel**

Update `Views/Product/Display.cshtml`:

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.Product
@{
    ViewData["Title"] = "Product Details";
    var galleryImages = (Model.Images ?? new List<WebBanHang_PhanDuongQuocNhat.Models.ProductImage>())
        .Where(i => !string.IsNullOrWhiteSpace(i.Url))
        .ToList();

    if (!galleryImages.Any() && !string.IsNullOrWhiteSpace(Model.ImageUrl))
    {
        galleryImages.Add(new WebBanHang_PhanDuongQuocNhat.Models.ProductImage
        {
            Url = Model.ImageUrl!
        });
    }
}

<h2>Product Details</h2>

<div class="card" style="max-width: 720px;">
    <div class="card-body">
        @if (galleryImages.Any())
        {
            var carouselId = $"productCarousel-{Model.Id}";
            <div id="@carouselId" class="carousel slide mb-3" data-bs-ride="false">
                @if (galleryImages.Count > 1)
                {
                    <div class="carousel-indicators">
                        @for (var i = 0; i < galleryImages.Count; i++)
                        {
                            <button type="button"
                                    data-bs-target="#@carouselId"
                                    data-bs-slide-to="@i"
                                    class="@(i == 0 ? "active" : null)"
                                    aria-current="@(i == 0 ? "true" : "false")"
                                    aria-label="Slide @(i + 1)"></button>
                        }
                    </div>
                }

                <div class="carousel-inner rounded">
                    @for (var i = 0; i < galleryImages.Count; i++)
                    {
                        <div class="carousel-item @(i == 0 ? "active" : null)">
                            <img src="@galleryImages[i].Url"
                                 alt="@Model.Name"
                                 class="d-block w-100"
                                 style="max-height: 320px; object-fit: cover;" />
                        </div>
                    }
                </div>

                @if (galleryImages.Count > 1)
                {
                    <button class="carousel-control-prev" type="button" data-bs-target="#@carouselId" data-bs-slide="prev">
                        <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                        <span class="visually-hidden">Previous</span>
                    </button>
                    <button class="carousel-control-next" type="button" data-bs-target="#@carouselId" data-bs-slide="next">
                        <span class="carousel-control-next-icon" aria-hidden="true"></span>
                        <span class="visually-hidden">Next</span>
                    </button>
                }
            </div>
        }
        else
        {
            <div class="rounded border d-flex align-items-center justify-content-center mb-3"
                 style="height: 320px; background: #f8f9fa;">
                <span>No image available</span>
            </div>
        }

        <h4 class="mb-3">@Model.Name</h4>
        <p><strong>Price:</strong> @Model.Price</p>
        <p><strong>Description:</strong> @Model.Description</p>
        <p><strong>Category:</strong> @ViewBag.CategoryName</p>
    </div>
</div>

<div class="mt-3">
    <a asp-action="Index" class="btn btn-secondary">Back to List</a>
</div>
```

- [ ] **Step 3: Run application build verification**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS.

- [ ] **Step 4: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Views/Product/Display.cshtml
git commit -m "feat: add product image carousel"
```

### Task 5: Full Verification With Tests And Manual Gallery Flow

**Files:**
- Read: `WebBanHang_PhanDuongQuocNhat/appsettings.json`
- Read: `WebBanHang_PhanDuongQuocNhat/Views/Product/*.cshtml`

- [ ] **Step 1: Run the full automated test suite**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj`

Expected: PASS.

- [ ] **Step 2: Run application build verification**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS.

- [ ] **Step 3: Start the app locally**

Run: `dotnet run --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj --urls http://localhost:5055`

Expected: app starts on `http://localhost:5055`.

- [ ] **Step 4: Verify multi-image add flow manually**

Manual sequence:

1. Open `/Product/Add`
2. Fill in product fields
3. Select 2 or more images in the file picker
4. Submit the form

Expected:

- Product is created successfully
- Product appears in `/Product/Index`
- Thumbnail uses the first uploaded image

- [ ] **Step 5: Verify carousel and append behavior manually**

Manual sequence:

1. Open `/Product/Display/{id}` for the new product
2. Verify the carousel can move through all uploaded images
3. Open `/Product/Update/{id}`
4. Upload one or more additional images
5. Submit and return to detail

Expected:

- Carousel shows the original images plus the newly added ones
- Existing images are still present
- `Index` still shows the primary `ImageUrl`

- [ ] **Step 6: Verify legacy fallback manually**

Manual sequence:

1. Use or create a product record that has `ImageUrl` but no `ProductImages`
2. Open `/Product/Display/{id}`

Expected:

- Detail page still shows an image
- No crash or null-reference issue occurs

- [ ] **Step 7: Commit**

```bash
git add .
git commit -m "test: verify multi-image product flow end to end"
```
