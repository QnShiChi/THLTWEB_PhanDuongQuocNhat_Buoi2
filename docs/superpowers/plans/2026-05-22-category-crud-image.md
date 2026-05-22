# Category CRUD And Image Upload Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Them CRUD day du cho `Category`, ho tro upload 1 anh chinh vao `wwwroot/images`, va hien thi anh trong danh sach va chi tiet category.

**Architecture:** Mo rong `Category` va `ICategoryRepository` theo cung pattern mock in-memory dang dung cho `Product`, bo sung `CategoryController` voi cac action CRUD va xu ly `IFormFile`, sau do hoan thien cac Razor view `Category` de nhap lieu, xem chi tiet, sua va xoa.

**Tech Stack:** ASP.NET Core MVC, Razor Views, .NET 8, Bootstrap, file upload qua `IFormFile`

---

### Task 1: Extend Category model and repository contracts

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Models/Category.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/ICategoryRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/MockCategoryRepository.cs`
- Test: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

- [ ] **Step 1: Add `ImageUrl` and safe defaults to `Category`**

```csharp
using System.ComponentModel.DataAnnotations;

namespace WebBanHang_PhanDuongQuocNhat.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
    }
}
```

- [ ] **Step 2: Expand `ICategoryRepository` for full CRUD**

```csharp
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAllCategories();
        Category? GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
    }
}
```

- [ ] **Step 3: Implement CRUD behavior in `MockCategoryRepository`**

```csharp
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categoryList;

        public MockCategoryRepository()
        {
            _categoryList = new List<Category>
            {
                new Category { Id = 1, Name = "Laptop" },
                new Category { Id = 2, Name = "Desktop" },
            };
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _categoryList;
        }

        public Category? GetById(int id)
        {
            return _categoryList.FirstOrDefault(c => c.Id == id);
        }

        public void Add(Category category)
        {
            category.Id = _categoryList.Any() ? _categoryList.Max(c => c.Id) + 1 : 1;
            _categoryList.Add(category);
        }

        public void Update(Category category)
        {
            var index = _categoryList.FindIndex(c => c.Id == category.Id);
            if (index != -1)
            {
                _categoryList[index] = category;
            }
        }

        public void Delete(int id)
        {
            var category = _categoryList.FirstOrDefault(c => c.Id == id);
            if (category != null)
            {
                _categoryList.Remove(category);
            }
        }
    }
}
```

- [ ] **Step 4: Build to confirm the model and repository changes compile**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: Build succeeds or only shows unrelated file-lock issues from the running Visual Studio instance.

### Task 2: Implement CategoryController CRUD and image upload

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/CategoryController.cs`
- Test: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

- [ ] **Step 1: Inject hosting environment into `CategoryController`**

```csharp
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
    }
}
```

- [ ] **Step 2: Add full CRUD actions and image save helper logic**

```csharp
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
```

- [ ] **Step 3: Build to verify controller changes compile**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: Build succeeds or only shows the existing file-lock issue if Visual Studio is still running the app.

### Task 3: Build Category views for CRUD and image display

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Category/Index.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/Category/Add.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/Category/Display.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/Category/Update.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/Category/Delete.cshtml`
- Test: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

- [ ] **Step 1: Update `Index.cshtml` with action links and optional image preview**

```cshtml
@model IEnumerable<WebBanHang_PhanDuongQuocNhat.Models.Category>
@{
    ViewData["Title"] = "Category List";
}

<div class="d-flex justify-content-between align-items-center mb-3">
    <h2 class="mb-0">Categories</h2>
    <a asp-action="Add" class="btn btn-primary">Add Category</a>
</div>

<table class="table">
    <thead>
        <tr>
            <th>Image</th>
            <th>Id</th>
            <th>Name</th>
            <th>Actions</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var category in Model)
        {
            <tr>
                <td>
                    @if (!string.IsNullOrWhiteSpace(category.ImageUrl))
                    {
                        <img src="@category.ImageUrl" alt="@category.Name" style="width: 72px; height: 72px; object-fit: cover;" class="rounded" />
                    }
                </td>
                <td>@category.Id</td>
                <td>@category.Name</td>
                <td>
                    <a asp-action="Display" asp-route-id="@category.Id">View</a> |
                    <a asp-action="Update" asp-route-id="@category.Id">Edit</a> |
                    <a asp-action="Delete" asp-route-id="@category.Id">Delete</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

- [ ] **Step 2: Create `Add.cshtml` with multipart upload**

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.Category
@{
    ViewData["Title"] = "Add Category";
}

<h1>Add Category</h1>

<form asp-action="Add" method="post" enctype="multipart/form-data">
    <div asp-validation-summary="All" class="text-danger"></div>

    <div class="form-group mb-3">
        <label asp-for="Name"></label>
        <input asp-for="Name" class="form-control" />
        <span asp-validation-for="Name" class="text-danger"></span>
    </div>

    <div class="form-group mb-3">
        <label for="imageFile">Category Image</label>
        <input type="file" id="imageFile" name="imageFile" class="form-control" accept="image/*" />
    </div>

    <button type="submit" class="btn btn-primary">Add</button>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

- [ ] **Step 3: Create `Display.cshtml`, `Update.cshtml`, and `Delete.cshtml`**

```cshtml
@* Display.cshtml *@
@model WebBanHang_PhanDuongQuocNhat.Models.Category
@{
    ViewData["Title"] = "Category Details";
}

<h2>Category Details</h2>

<div class="card" style="max-width: 720px;">
    <div class="card-body">
        @if (!string.IsNullOrWhiteSpace(Model.ImageUrl))
        {
            <img src="@Model.ImageUrl" alt="@Model.Name" class="img-fluid rounded mb-3" style="max-height: 320px; object-fit: cover;" />
        }

        <h4 class="mb-3">@Model.Name</h4>
        <p><strong>Id:</strong> @Model.Id</p>
    </div>
</div>

<div class="mt-3">
    <a asp-action="Index" class="btn btn-secondary">Back to List</a>
</div>
```

```cshtml
@* Update.cshtml *@
@model WebBanHang_PhanDuongQuocNhat.Models.Category
@{
    ViewData["Title"] = "Update Category";
}

<h1>Update Category</h1>

<form asp-action="Update" method="post" enctype="multipart/form-data">
    <input type="hidden" asp-for="Id" />
    <input type="hidden" asp-for="ImageUrl" />

    <div asp-validation-summary="All" class="text-danger"></div>

    <div class="form-group mb-3">
        <label asp-for="Name"></label>
        <input asp-for="Name" class="form-control" />
        <span asp-validation-for="Name" class="text-danger"></span>
    </div>

    @if (!string.IsNullOrWhiteSpace(Model.ImageUrl))
    {
        <div class="mb-3">
            <img src="@Model.ImageUrl" alt="@Model.Name" style="width: 120px; height: 120px; object-fit: cover;" class="rounded" />
        </div>
    }

    <div class="form-group mb-3">
        <label for="imageFile">Replace Image</label>
        <input type="file" id="imageFile" name="imageFile" class="form-control" accept="image/*" />
    </div>

    <button type="submit" class="btn btn-primary">Update</button>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

```cshtml
@* Delete.cshtml *@
@model WebBanHang_PhanDuongQuocNhat.Models.Category
@{
    ViewData["Title"] = "Delete Category";
}

<h2>Delete Category</h2>
<p>Are you sure you want to delete this category?</p>

<div class="mb-3">
    <strong>@Model.Name</strong>
</div>

<form asp-action="DeleteConfirmed" method="post">
    <input type="hidden" asp-for="Id" />
    <button type="submit" class="btn btn-danger">Delete</button>
    <a asp-action="Index" class="btn btn-secondary">Cancel</a>
</form>
```

- [ ] **Step 4: Build to verify Razor views compile**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: Build succeeds and Category views compile without Razor errors.

### Task 4: Verify end-to-end Category CRUD and image upload

**Files:**
- Read: `WebBanHang_PhanDuongQuocNhat/wwwroot/images`
- Test: manual browser verification through the running app

- [ ] **Step 1: Run the app**

Run: `dotnet run --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
Expected: ASP.NET Core app starts and prints local URLs.

- [ ] **Step 2: Verify create and list flow**

Open `/Category/Add`, create a category with an image, and submit.
Expected: Redirect to `/Category/Index`, row appears in the table, and image thumbnail renders if present.

- [ ] **Step 3: Verify detail and update flow**

Open `/Category/Display/{id}` for the new category, then `/Category/Update/{id}` and replace the image.
Expected: Detail page shows correct name and image, and update keeps working when no new image is chosen.

- [ ] **Step 4: Verify delete flow**

Open `/Category/Delete/{id}` and confirm deletion.
Expected: Redirect back to `/Category/Index` and the deleted category no longer appears.

- [ ] **Step 5: Verify uploaded file exists**

Check: `WebBanHang_PhanDuongQuocNhat/wwwroot/images`
Expected: Uploaded category image file exists on disk and is served successfully by the app.
