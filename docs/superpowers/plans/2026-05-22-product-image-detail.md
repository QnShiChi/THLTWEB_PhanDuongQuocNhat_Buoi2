# Product Image Detail Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Them upload 1 anh chinh cho san pham vao `wwwroot/images`, hien thi chi tiet san pham day du, va them loi vao trang tao san pham.

**Architecture:** Mo rong model `Product` voi truong `ImageUrl`, cap nhat `ProductController` de nhan `IFormFile` va luu file vao `wwwroot/images`, sau do render anh trong `Display`. Giu nguyen mock repository va mau MVC hien co, chi sua cac file dang tham gia truc tiep vao luong Product.

**Tech Stack:** ASP.NET Core MVC, Razor Views, .NET 8, Bootstrap, file upload qua `IFormFile`

---

### Task 1: Extend Product data for image paths

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Models/Product.cs`
- Test: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

- [ ] **Step 1: Add `ImageUrl` to `Product` and initialize required strings**

```csharp
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_PhanDuongQuocNhat.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 10000.00)]
        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public string? ImageUrl { get; set; }
    }
}
```

- [ ] **Step 2: Build to confirm the model change compiles**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: Build succeeds or only shows existing nullable warnings outside this task.

### Task 2: Handle image upload in ProductController

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`
- Test: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

- [ ] **Step 1: Inject hosting environment and keep category list reusable**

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

        private void LoadCategories()
        {
            var categories = _categoryRepository.GetAllCategories();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
    }
}
```

- [ ] **Step 2: Update `Add` actions to save uploaded files into `wwwroot/images`**

```csharp
public IActionResult Add()
{
    LoadCategories();
    return View();
}

[HttpPost]
public async Task<IActionResult> Add(Product product, IFormFile? imageFile)
{
    if (!ModelState.IsValid)
    {
        LoadCategories();
        return View(product);
    }

    if (imageFile is not null && imageFile.Length > 0)
    {
        var imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
        Directory.CreateDirectory(imagesFolder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
        var filePath = Path.Combine(imagesFolder, fileName);

        await using var stream = System.IO.File.Create(filePath);
        await imageFile.CopyToAsync(stream);

        product.ImageUrl = $"/images/{fileName}";
    }

    _productRepository.Add(product);
    return RedirectToAction("Index");
}
```

- [ ] **Step 3: Restore category list in `Update` POST if model validation fails**

```csharp
[HttpPost]
public IActionResult Update(Product product)
{
    if (ModelState.IsValid)
    {
        _productRepository.Update(product);
        return RedirectToAction("Index");
    }

    LoadCategories();
    return View(product);
}
```

- [ ] **Step 4: Build to verify controller compiles**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: Build succeeds.

### Task 3: Update Product views for navigation, upload, and detail rendering

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Add.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Display.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Index.cshtml`
- Test: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

- [ ] **Step 1: Add multipart upload input to `Add.cshtml`**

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
        <textarea asp-for="Description" class="form-control"></textarea>
        <span asp-validation-for="Description" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label asp-for="CategoryId">Category</label>
        <select asp-for="CategoryId" asp-items="ViewBag.Categories" class="form-control"></select>
        <span asp-validation-for="CategoryId" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label for="imageFile">Product Image</label>
        <input type="file" id="imageFile" name="imageFile" class="form-control" accept="image/*" />
    </div>

    <button type="submit" class="btn btn-primary">Add</button>
</form>
```

- [ ] **Step 2: Expand `Display.cshtml` to show image and full details**

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.Product
@{
    ViewData["Title"] = "Product Details";
}

<h2>Product Details</h2>

<div class="card" style="max-width: 720px;">
    <div class="card-body">
        @if (!string.IsNullOrWhiteSpace(Model.ImageUrl))
        {
            <img src="@Model.ImageUrl" alt="@Model.Name" class="img-fluid rounded mb-3" style="max-height: 320px; object-fit: cover;" />
        }

        <h4 class="mb-3">@Model.Name</h4>
        <p><strong>Price:</strong> @Model.Price</p>
        <p><strong>Description:</strong> @Model.Description</p>
        <p><strong>Category Id:</strong> @Model.CategoryId</p>
    </div>
</div>

<div class="mt-3">
    <a asp-action="Index" class="btn btn-secondary">Back to List</a>
</div>
```

- [ ] **Step 3: Add an `Add Product` entry point in `Index.cshtml`**

```cshtml
@model IEnumerable<Product>

<div class="d-flex justify-content-between align-items-center mb-3">
    <h2 class="mb-0">Products</h2>
    <a asp-action="Add" class="btn btn-primary">Add Product</a>
</div>
```

Keep the existing product table below this header block.

- [ ] **Step 4: Build to verify Razor views compile**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: Build succeeds and the Product views compile without Razor errors.

### Task 4: Verify the end-to-end product flow

**Files:**
- Read: `WebBanHang_PhanDuongQuocNhat/bin/Debug/net8.0/`
- Test: manual browser verification through the running app

- [ ] **Step 1: Run the app**

Run: `dotnet run --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: ASP.NET Core app starts and prints local URLs.

- [ ] **Step 2: Verify the add flow manually**

Open `/Product/Add`, create a product with an image, and submit.
Expected: Redirect to `/Product/Index` and the new product appears in the list.

- [ ] **Step 3: Verify the detail flow manually**

Open `/Product/Display/{id}` for the product just created.
Expected: Page shows name, price, description, category id, and the uploaded image from `/images/...`.

- [ ] **Step 4: Verify the uploaded file exists**

Check: `WebBanHang_PhanDuongQuocNhat/wwwroot/images`
Expected: The image file exists on disk and is served successfully by the app.
