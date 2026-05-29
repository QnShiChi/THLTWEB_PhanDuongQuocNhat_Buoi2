# DB-Backed Product And Category CRUD Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace mock-backed runtime CRUD with SQL Server-backed EF CRUD for `Product` and `Category`, keep the current UI, and show explicit empty states when the database has no records.

**Architecture:** Keep the repository pattern already present in the project, complete the EF repository implementations, and move both controllers onto the async repository contracts. Preserve the existing Razor UI and image-upload flow, with a narrow view update only for empty states and category-delete validation messaging.

**Tech Stack:** ASP.NET Core MVC, Entity Framework Core 8, SQL Server, Razor Views, xUnit for automated tests

---

## File Structure

**Existing files to modify**

- `WebBanHang_PhanDuongQuocNhat/Repositories/ICategoryRepository`
- `WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository`
- `WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Repositories/EFCategoryRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/CategoryController.cs`
- `WebBanHang_PhanDuongQuocNhat/Views/Product/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Category/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Product/Update.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Category/Delete.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Program.cs`
- `WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

**Existing files to read during implementation**

- `WebBanHang_PhanDuongQuocNhat/Models/ApplicationDbContext.cs`
- `WebBanHang_PhanDuongQuocNhat/Models/Product.cs`
- `WebBanHang_PhanDuongQuocNhat/Models/Category.cs`
- `WebBanHang_PhanDuongQuocNhat/Views/Product/Add.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Category/Update.cshtml`

**New files to create**

- `WebBanHang_PhanDuongQuocNhat.Tests/Repository/CategoryRepositoryTests.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/Repository/ProductRepositoryTests.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/Controllers/CategoryControllerTests.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/Controllers/ProductControllerTests.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/TestSupport/TestDbContextFactory.cs`

The plan keeps repository, controller, and view work separated so each task stays bounded and reviewable.

### Task 1: Add Test Infrastructure For EF Repository And Controller Work

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj`
- Modify: `WebBanHang_PhanDuongQuocNhat.Tests/Program.cs`
- Create: `WebBanHang_PhanDuongQuocNhat.Tests/TestSupport/TestDbContextFactory.cs`

- [ ] **Step 1: Write the failing test-support scaffold**

Add a factory class that the tests will depend on before it exists:

```csharp
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

public static class TestDbContextFactory
{
    public static ApplicationDbContext CreateContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}
```

- [ ] **Step 2: Run test project build to verify it fails**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj`

Expected: FAIL because the test project does not yet reference `Microsoft.EntityFrameworkCore.Sqlite` and a test framework.

- [ ] **Step 3: Add the minimal test dependencies and convert the placeholder runner into a test project**

Update the test project file to:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.23" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.11.1" />
    <PackageReference Include="xunit" Version="2.9.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Moq" Version="4.20.72" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\\WebBanHang_PhanDuongQuocNhat\\WebBanHang_PhanDuongQuocNhat.csproj" />
  </ItemGroup>
</Project>
```

Replace `Program.cs` with a single placeholder test so the project compiles as a test assembly:

```csharp
namespace WebBanHang_PhanDuongQuocNhat.Tests;

public class SmokeTest
{
    [Fact]
    public void Placeholder()
    {
        Assert.True(true);
    }
}
```

- [ ] **Step 4: Run the test project to verify the scaffolding passes**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj`

Expected: PASS with one placeholder test.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj WebBanHang_PhanDuongQuocNhat.Tests/Program.cs WebBanHang_PhanDuongQuocNhat.Tests/TestSupport/TestDbContextFactory.cs
git commit -m "test: add EF-backed test infrastructure"
```

### Task 2: Complete EF Repositories And Add Repository Tests

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/ICategoryRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/EFCategoryRepository.cs`
- Create: `WebBanHang_PhanDuongQuocNhat.Tests/Repository/ProductRepositoryTests.cs`
- Create: `WebBanHang_PhanDuongQuocNhat.Tests/Repository/CategoryRepositoryTests.cs`

- [ ] **Step 1: Write the failing repository tests**

Create `ProductRepositoryTests.cs`:

```csharp
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;
using WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Repository;

public class ProductRepositoryTests
{
    [Fact]
    public async Task AddAsync_Persists_Product_And_Category_Link()
    {
        await using var context = TestDbContextFactory.CreateContext();
        context.Categories.Add(new Category { Name = "Phones" });
        await context.SaveChangesAsync();

        var repository = new EFProductRepository(context);
        var product = new Product
        {
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = context.Categories.Single().Id
        };

        await repository.AddAsync(product);

        var saved = await repository.GetByIdAsync(product.Id);
        Assert.Equal("Pixel", saved.Name);
        Assert.NotNull(saved.Category);
        Assert.Equal("Phones", saved.Category!.Name);
    }

    [Fact]
    public async Task DeleteAsync_When_Product_Does_Not_Exist_Does_Not_Throw()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var repository = new EFProductRepository(context);

        await repository.DeleteAsync(999);
    }
}
```

Create `CategoryRepositoryTests.cs`:

```csharp
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;
using WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Repository;

public class CategoryRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_Returns_Empty_When_No_Categories_Exist()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var repository = new EFCategoryRepository(context);

        var categories = await repository.GetAllAsync();

        Assert.Empty(categories);
    }

    [Fact]
    public async Task HasProductsAsync_Returns_True_When_Category_Is_In_Use()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var category = new Category { Name = "Laptops" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        context.Products.Add(new Product
        {
            Name = "XPS",
            Price = 1200,
            Description = "Ultrabook",
            CategoryId = category.Id
        });
        await context.SaveChangesAsync();

        var repository = new EFCategoryRepository(context);

        var result = await repository.HasProductsAsync(category.Id);

        Assert.True(result);
    }
}
```

- [ ] **Step 2: Run the repository tests to verify they fail**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter Repository`

Expected: FAIL because `EFCategoryRepository` is incomplete and `ICategoryRepository` does not yet expose `HasProductsAsync`.

- [ ] **Step 3: Write the minimal repository implementation**

Update `IProductRepository.cs`:

```csharp
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
```

Update `ICategoryRepository.cs`:

```csharp
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
        Task<bool> HasProductsAsync(int categoryId);
    }
}
```

Update `EFProductRepository.cs`:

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
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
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

Update `EFCategoryRepository.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public EFCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return;
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            return await _context.Products.AnyAsync(p => p.CategoryId == categoryId);
        }
    }
}
```

- [ ] **Step 4: Run the repository tests to verify they pass**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter Repository`

Expected: PASS for all repository tests.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository.cs WebBanHang_PhanDuongQuocNhat/Repositories/ICategoryRepository.cs WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs WebBanHang_PhanDuongQuocNhat/Repositories/EFCategoryRepository.cs WebBanHang_PhanDuongQuocNhat.Tests/Repository/ProductRepositoryTests.cs WebBanHang_PhanDuongQuocNhat.Tests/Repository/CategoryRepositoryTests.cs
git commit -m "feat: complete EF repositories for catalog data"
```

### Task 3: Convert ProductController To Async DB-Backed CRUD

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Update.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat.Tests/Controllers/ProductControllerTests.cs`

- [ ] **Step 1: Write the failing ProductController tests**

Create `ProductControllerTests.cs`:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class ProductControllerTests
{
    [Fact]
    public async Task Index_Returns_View_With_Empty_Model()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Product>());

        var categoryRepository = new Mock<ICategoryRepository>();
        var environment = new Mock<IWebHostEnvironment>();

        var controller = new ProductController(productRepository.Object, categoryRepository.Object, environment.Object);

        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Product>>(view.Model);
        Assert.Empty(model);
    }

    [Fact]
    public async Task Update_When_Product_Does_Not_Exist_Returns_NotFound()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Product?)null);

        var categoryRepository = new Mock<ICategoryRepository>();
        var environment = new Mock<IWebHostEnvironment>();

        var controller = new ProductController(productRepository.Object, categoryRepository.Object, environment.Object);

        var result = await controller.Update(7);

        Assert.IsType<NotFoundResult>(result);
    }
}
```

- [ ] **Step 2: Run the ProductController tests to verify they fail**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter ProductControllerTests`

Expected: FAIL because `ProductController` still uses synchronous repository methods and signatures.

- [ ] **Step 3: Write the minimal async controller implementation**

Replace `ProductController.cs` with:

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
        public async Task<IActionResult> Add(Product product, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(product);
            }

            product.ImageUrl = await SaveImageAsync(imageFile, product.ImageUrl);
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
        public async Task<IActionResult> Update(Product product, IFormFile? imageFile)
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

            product.ImageUrl = await SaveImageAsync(imageFile, existingProduct.ImageUrl);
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
```

Update `Views/Product/Update.cshtml` to preserve current DB-backed fields:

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
        <label for="imageFile">Replace Image</label>
        <input type="file" id="imageFile" name="imageFile" class="form-control" accept="image/*" />
    </div>

    <button type="submit" class="btn btn-primary">Update</button>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

- [ ] **Step 4: Run the ProductController tests to verify they pass**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter ProductControllerTests`

Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs WebBanHang_PhanDuongQuocNhat/Views/Product/Update.cshtml WebBanHang_PhanDuongQuocNhat.Tests/Controllers/ProductControllerTests.cs
git commit -m "feat: move product CRUD to EF repositories"
```

### Task 4: Convert CategoryController To Async DB-Backed CRUD With Delete Guard

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/CategoryController.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Category/Delete.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat.Tests/Controllers/CategoryControllerTests.cs`

- [ ] **Step 1: Write the failing CategoryController tests**

Create `CategoryControllerTests.cs`:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class CategoryControllerTests
{
    [Fact]
    public async Task Index_Returns_Empty_Model_When_No_Categories_Exist()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Category>());
        var environment = new Mock<IWebHostEnvironment>();

        var controller = new CategoryController(repository.Object, environment.Object);

        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Category>>(view.Model);
        Assert.Empty(model);
    }

    [Fact]
    public async Task DeleteConfirmed_When_Category_Has_Products_Returns_View_With_Error()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Category { Id = 2, Name = "Laptops" });
        repository.Setup(r => r.HasProductsAsync(2)).ReturnsAsync(true);
        var environment = new Mock<IWebHostEnvironment>();

        var controller = new CategoryController(repository.Object, environment.Object);

        var result = await controller.DeleteConfirmed(2);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Delete", view.ViewName ?? "Delete");
        Assert.False(controller.ModelState.IsValid);
    }
}
```

- [ ] **Step 2: Run the CategoryController tests to verify they fail**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter CategoryControllerTests`

Expected: FAIL because the controller is still synchronous and does not yet guard category deletion.

- [ ] **Step 3: Write the minimal async controller implementation**

Replace `CategoryController.cs` with:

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

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        public async Task<IActionResult> Display(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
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
            await _categoryRepository.AddAsync(category);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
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

            var existingCategory = await _categoryRepository.GetByIdAsync(category.Id);
            if (existingCategory is null)
            {
                return NotFound();
            }

            category.ImageUrl = await SaveImageAsync(imageFile, existingCategory.ImageUrl);
            await _categoryRepository.UpdateAsync(category);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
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
```

Update `Views/Category/Delete.cshtml`:

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.Category
@{
    ViewData["Title"] = "Delete Category";
}

<h2>Delete Category</h2>
<p>Are you sure you want to delete this category?</p>

<div asp-validation-summary="All" class="text-danger mb-3"></div>

<div class="mb-3">
    <strong>@Model.Name</strong>
</div>

<form asp-action="DeleteConfirmed" method="post">
    <input type="hidden" asp-for="Id" />
    <button type="submit" class="btn btn-danger">Delete</button>
    <a asp-action="Index" class="btn btn-secondary">Cancel</a>
</form>
```

- [ ] **Step 4: Run the CategoryController tests to verify they pass**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj --filter CategoryControllerTests`

Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Controllers/CategoryController.cs WebBanHang_PhanDuongQuocNhat/Views/Category/Delete.cshtml WebBanHang_PhanDuongQuocNhat.Tests/Controllers/CategoryControllerTests.cs
git commit -m "feat: move category CRUD to EF repositories"
```

### Task 5: Update Empty States And Final Runtime Wiring

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Index.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Category/Index.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Program.cs`

- [ ] **Step 1: Write the failing assertions for the empty-state copy**

Extend the controller tests with exact assertions the views will rely on:

```csharp
Assert.Empty(model);
```

Then add a manual verification target that will fail until the views are updated:

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS build, but manual inspection of the two index views still shows English empty-state copy instead of the approved Vietnamese text.

- [ ] **Step 2: Update the views with the approved empty-state text**

Update the empty-state block in `Views/Product/Index.cshtml` to:

```cshtml
@if (!products.Any())
{
    <section class="empty-state">
        <h2>Chưa có sản phẩm</h2>
        <p>Hãy thêm sản phẩm đầu tiên để bắt đầu xây dựng danh mục.</p>
        <a asp-action="Add" class="button-primary">Create Product</a>
    </section>
}
```

Update the empty-state block in `Views/Category/Index.cshtml` to:

```cshtml
@if (!categories.Any())
{
    <section class="empty-state">
        <h2>Chưa có category</h2>
        <p>Hãy thêm category đầu tiên để tổ chức danh mục sản phẩm.</p>
        <a asp-action="Add" class="button-primary">Create Category</a>
    </section>
}
```

Ensure `Program.cs` remains wired to EF repositories:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
```

- [ ] **Step 3: Run the full automated test suite**

Run: `dotnet test WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj`

Expected: PASS.

- [ ] **Step 4: Run application build verification**

Run: `dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS with no compile errors.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Views/Product/Index.cshtml WebBanHang_PhanDuongQuocNhat/Views/Category/Index.cshtml WebBanHang_PhanDuongQuocNhat/Program.cs
git commit -m "feat: finalize DB-backed catalog runtime and empty states"
```

### Task 6: End-To-End Verification Against SQL Server

**Files:**
- Read: `WebBanHang_PhanDuongQuocNhat/appsettings.json`
- Read: `WebBanHang_PhanDuongQuocNhat/Views/Product/*.cshtml`
- Read: `WebBanHang_PhanDuongQuocNhat/Views/Category/*.cshtml`

- [ ] **Step 1: Start from a known-empty database state**

Run: `dotnet-ef database update --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj --startup-project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: PASS, database schema exists, no runtime migration errors.

- [ ] **Step 2: Run the app locally**

Run: `dotnet run --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`

Expected: The app starts and logs the local URL.

- [ ] **Step 3: Verify empty-state behavior manually**

Open:

- `/Product/Index`
- `/Category/Index`

Expected:

- Product page shows `Chưa có sản phẩm`
- Category page shows `Chưa có category`

- [ ] **Step 4: Verify real DB CRUD manually**

Manual sequence:

1. Create a category from `/Category/Add`
2. Create a product from `/Product/Add` and assign it to that category
3. Edit the product from `/Product/Update/{id}`
4. Edit the category from `/Category/Update/{id}`
5. Attempt to delete the category while the product still exists

Expected:

- create/update actions persist after page refresh
- product detail shows the real category name from DB
- category delete is blocked with `Category đang có sản phẩm, không thể xóa`

- [ ] **Step 5: Verify delete completion path**

Manual sequence:

1. Delete the product from `/Product/Delete/{id}`
2. Return to `/Category/Delete/{id}`
3. Delete the category

Expected:

- product disappears from `/Product/Index`
- category deletion succeeds only after the dependent product is gone

- [ ] **Step 6: Commit**

```bash
git add .
git commit -m "test: verify DB-backed catalog CRUD end to end"
```
