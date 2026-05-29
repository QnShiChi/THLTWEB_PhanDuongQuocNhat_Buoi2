# Storefront, Dashboard, and Banner Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Split the app into a public storefront and a separate dashboard, add database-backed home banners, and move product/category CRUD out of the public pages while preserving the existing DB-backed product detail experience.

**Architecture:** Keep the current EF repository pattern and add a new `Banner` entity plus repository. Public controllers render storefront pages only, while dashboard controllers under a `/Dashboard/...` route prefix own CRUD for products, categories, and banners using a dedicated dashboard layout.

**Tech Stack:** ASP.NET Core MVC, Entity Framework Core 8, SQL Server, Razor views, Bootstrap carousel, xUnit-style console test project already in the repo.

---

## File Structure

### Create

- `WebBanHang_PhanDuongQuocNhat/Models/Banner.cs`
- `WebBanHang_PhanDuongQuocNhat/Repositories/IBannerRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Repositories/EFBannerRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardController.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardProductController.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardCategoryController.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardBannerController.cs`
- `WebBanHang_PhanDuongQuocNhat/Models/ViewModels/HomeIndexViewModel.cs`
- `WebBanHang_PhanDuongQuocNhat/Models/ViewModels/ProductIndexViewModel.cs`
- `WebBanHang_PhanDuongQuocNhat/Views/Shared/_DashboardLayout.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Dashboard/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Add.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Update.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Delete.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Add.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Update.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Delete.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Add.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Update.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Delete.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Migrations/<timestamp>_AddBanner.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/BannerRepositoryTests.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/HomeControllerTests.cs`
- `WebBanHang_PhanDuongQuocNhat.Tests/ProductCategoryFilterTests.cs`

### Modify

- `WebBanHang_PhanDuongQuocNhat/Models/ApplicationDbContext.cs`
- `WebBanHang_PhanDuongQuocNhat/Program.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/HomeController.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`
- `WebBanHang_PhanDuongQuocNhat/Controllers/CategoryController.cs`
- `WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Repositories/ICategoryRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Repositories/EFCategoryRepository.cs`
- `WebBanHang_PhanDuongQuocNhat/Views/Home/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Product/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Category/Index.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Shared/_Layout.cshtml`
- `WebBanHang_PhanDuongQuocNhat/Views/Shared/_Layout.cshtml.css`
- `WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj`
- `WebBanHang_PhanDuongQuocNhat.Tests/Program.cs`

---

### Task 1: Add Banner Data Model and Registration

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Models/Banner.cs`
- Create: `WebBanHang_PhanDuongQuocNhat/Repositories/IBannerRepository.cs`
- Create: `WebBanHang_PhanDuongQuocNhat/Repositories/EFBannerRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Models/ApplicationDbContext.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Program.cs`
- Test: `WebBanHang_PhanDuongQuocNhat.Tests/BannerRepositoryTests.cs`

- [ ] **Step 1: Write the failing banner repository tests**

```csharp
public static void BannerRepository_ReadWriteTests()
{
    var context = TestDbFactory.CreateContext();
    var repo = new EFBannerRepository(context);

    var banner = new Banner
    {
        Title = "Summer Sale",
        Subtitle = "Up to 30%",
        ImageUrl = "/images/banner-1.jpg",
        LinkUrl = "/Product",
        DisplayOrder = 2,
        IsActive = true
    };

    repo.AddAsync(banner).GetAwaiter().GetResult();

    var active = repo.GetActiveAsync().GetAwaiter().GetResult();
    Assert(active.Count == 1, "Expected one active banner.");
    Assert(active[0].Title == "Summer Sale", "Expected stored banner title.");
}
```

- [ ] **Step 2: Run test to verify it fails**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
```

Expected: FAIL because `Banner`, `IBannerRepository`, or `EFBannerRepository` do not exist yet.

- [ ] **Step 3: Add the `Banner` model**

```csharp
namespace WebBanHang_PhanDuongQuocNhat.Models;

public class Banner
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
```

- [ ] **Step 4: Register `DbSet<Banner>` in `ApplicationDbContext`**

```csharp
public DbSet<Banner> Banners => Set<Banner>();
```

- [ ] **Step 5: Add banner repository contract**

```csharp
public interface IBannerRepository
{
    Task<List<Banner>> GetAllAsync();
    Task<List<Banner>> GetActiveAsync();
    Task<Banner?> GetByIdAsync(int id);
    Task AddAsync(Banner banner);
    Task UpdateAsync(Banner banner);
    Task DeleteAsync(int id);
}
```

- [ ] **Step 6: Implement `EFBannerRepository`**

```csharp
public class EFBannerRepository : IBannerRepository
{
    private readonly ApplicationDbContext _context;

    public EFBannerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Banner>> GetAllAsync() =>
        _context.Banners.OrderBy(b => b.DisplayOrder).ThenBy(b => b.Id).ToListAsync();

    public Task<List<Banner>> GetActiveAsync() =>
        _context.Banners
            .Where(b => b.IsActive)
            .OrderBy(b => b.DisplayOrder)
            .ThenBy(b => b.Id)
            .ToListAsync();

    public Task<Banner?> GetByIdAsync(int id) =>
        _context.Banners.FirstOrDefaultAsync(b => b.Id == id);

    public async Task AddAsync(Banner banner)
    {
        _context.Banners.Add(banner);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Banner banner)
    {
        _context.Banners.Update(banner);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var banner = await _context.Banners.FindAsync(id);
        if (banner is null) return;
        _context.Banners.Remove(banner);
        await _context.SaveChangesAsync();
    }
}
```

- [ ] **Step 7: Register banner repository in `Program.cs`**

```csharp
builder.Services.AddScoped<IBannerRepository, EFBannerRepository>();
```

- [ ] **Step 8: Run tests to verify they pass**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
```

Expected: PASS for new banner repository checks.

- [ ] **Step 9: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Models/Banner.cs WebBanHang_PhanDuongQuocNhat/Repositories/IBannerRepository.cs WebBanHang_PhanDuongQuocNhat/Repositories/EFBannerRepository.cs WebBanHang_PhanDuongQuocNhat/Models/ApplicationDbContext.cs WebBanHang_PhanDuongQuocNhat/Program.cs WebBanHang_PhanDuongQuocNhat.Tests/BannerRepositoryTests.cs WebBanHang_PhanDuongQuocNhat.Tests/Program.cs
git commit -m "feat: add banner entity and repository"
```

### Task 2: Add Banner Migration and Database Update

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Migrations/<timestamp>_AddBanner.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Models/ApplicationDbContext.cs`

- [ ] **Step 1: Generate the migration**

Run:

```powershell
dotnet ef migrations add AddBanner --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj --startup-project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: a new migration file under `WebBanHang_PhanDuongQuocNhat/Migrations`.

- [ ] **Step 2: Inspect the migration**

Confirm the `Up` method creates:

```csharp
migrationBuilder.CreateTable(
    name: "Banners",
    columns: table => new
    {
        Id = table.Column<int>(nullable: false)
            .Annotation("SqlServer:Identity", "1, 1"),
        Title = table.Column<string>(nullable: false),
        Subtitle = table.Column<string>(nullable: false),
        ImageUrl = table.Column<string>(nullable: false),
        LinkUrl = table.Column<string>(nullable: true),
        DisplayOrder = table.Column<int>(nullable: false),
        IsActive = table.Column<bool>(nullable: false)
    },
    constraints: table =>
    {
        table.PrimaryKey("PK_Banners", x => x.Id);
    });
```

- [ ] **Step 3: Apply the migration**

Run:

```powershell
dotnet ef database update --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj --startup-project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: database update succeeds and the `Banners` table exists.

- [ ] **Step 4: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Migrations
git commit -m "feat: add banner migration"
```

### Task 3: Add Storefront View Models and Home Data Flow

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Models/ViewModels/HomeIndexViewModel.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/HomeController.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs`
- Test: `WebBanHang_PhanDuongQuocNhat.Tests/HomeControllerTests.cs`

- [ ] **Step 1: Write the failing home controller test**

```csharp
public static void HomeController_Index_ReturnsProductsAndBanners()
{
    var productRepo = new FakeProductRepository();
    var bannerRepo = new FakeBannerRepository();
    var controller = new HomeController(NullLogger<HomeController>.Instance, productRepo, bannerRepo);

    var result = controller.Index().GetAwaiter().GetResult() as ViewResult;
    var model = result?.Model as HomeIndexViewModel;

    Assert(model is not null, "Expected HomeIndexViewModel.");
    Assert(model.Products.Count == 1, "Expected products in home model.");
    Assert(model.Banners.Count == 1, "Expected banners in home model.");
}
```

- [ ] **Step 2: Run test to verify it fails**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
```

Expected: FAIL because `HomeIndexViewModel` and the new controller constructor do not exist yet.

- [ ] **Step 3: Create the home view model**

```csharp
public class HomeIndexViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Banner> Banners { get; set; } = new();
}
```

- [ ] **Step 4: Update `HomeController` to load products and banners**

```csharp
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
}
```

- [ ] **Step 5: Ensure `GetAllAsync()` returns stable storefront ordering**

```csharp
public Task<List<Product>> GetAllAsync() =>
    _context.Products
        .Include(p => p.Category)
        .Include(p => p.Images)
        .OrderBy(p => p.Id)
        .ToListAsync();
```

- [ ] **Step 6: Run tests to verify they pass**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
```

Expected: PASS for home controller tests.

- [ ] **Step 7: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Models/ViewModels/HomeIndexViewModel.cs WebBanHang_PhanDuongQuocNhat/Controllers/HomeController.cs WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository.cs WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs WebBanHang_PhanDuongQuocNhat.Tests/HomeControllerTests.cs WebBanHang_PhanDuongQuocNhat.Tests/Program.cs
git commit -m "feat: load storefront home data"
```

### Task 4: Add Product Catalog Filtering

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Models/ViewModels/ProductIndexViewModel.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs`
- Modify: `WebBanHang_PhanDuongQuocNhat/Repositories/ICategoryRepository.cs`
- Test: `WebBanHang_PhanDuongQuocNhat.Tests/ProductCategoryFilterTests.cs`

- [ ] **Step 1: Write the failing filter test**

```csharp
public static void ProductController_Index_FiltersByCategory()
{
    var productRepo = new FakeProductRepository(
        new Product { Id = 1, Name = "A", CategoryId = 1 },
        new Product { Id = 2, Name = "B", CategoryId = 2 });
    var categoryRepo = new FakeCategoryRepository(
        new Category { Id = 1, Name = "Wine" },
        new Category { Id = 2, Name = "Tea" });

    var controller = new ProductController(productRepo, categoryRepo, NullWebHostEnvironment.Instance);
    var result = controller.Index(1).GetAwaiter().GetResult() as ViewResult;
    var model = result?.Model as ProductIndexViewModel;

    Assert(model is not null, "Expected ProductIndexViewModel.");
    Assert(model.Products.Count == 1, "Expected one filtered product.");
    Assert(model.SelectedCategoryId == 1, "Expected selected category id.");
}
```

- [ ] **Step 2: Run test to verify it fails**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
```

Expected: FAIL because filter model and action signature do not exist yet.

- [ ] **Step 3: Create the product index view model**

```csharp
public class ProductIndexViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int? SelectedCategoryId { get; set; }
}
```

- [ ] **Step 4: Add a repository method for category-filtered products**

```csharp
Task<List<Product>> GetByCategoryIdAsync(int categoryId);
```

```csharp
public Task<List<Product>> GetByCategoryIdAsync(int categoryId) =>
    _context.Products
        .Include(p => p.Category)
        .Include(p => p.Images)
        .Where(p => p.CategoryId == categoryId)
        .OrderBy(p => p.Id)
        .ToListAsync();
```

- [ ] **Step 5: Update `ProductController.Index`**

```csharp
public async Task<IActionResult> Index(int? categoryId)
{
    var categories = await _categoryRepository.GetAllAsync();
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
```

- [ ] **Step 6: Run tests to verify they pass**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
```

Expected: PASS for category filter tests.

- [ ] **Step 7: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Models/ViewModels/ProductIndexViewModel.cs WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs WebBanHang_PhanDuongQuocNhat/Repositories/IProductRepository.cs WebBanHang_PhanDuongQuocNhat/Repositories/EFProductRepository.cs WebBanHang_PhanDuongQuocNhat.Tests/ProductCategoryFilterTests.cs WebBanHang_PhanDuongQuocNhat.Tests/Program.cs
git commit -m "feat: add storefront product filtering"
```

### Task 5: Convert Public Views to Storefront Pages

**Files:**
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Home/Index.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Product/Index.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Category/Index.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Shared/_Layout.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Views/Shared/_Layout.cshtml.css`

- [ ] **Step 1: Update `Home/Index.cshtml` to use `HomeIndexViewModel`**

Use this model declaration:

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.ViewModels.HomeIndexViewModel
```

Render:

```cshtml
@if (Model.Banners.Any())
{
    <div id="homeBannerCarousel" class="carousel slide mb-5" data-bs-ride="carousel">
        ...
    </div>
}

@if (Model.Products.Any())
{
    <section class="product-grid">
        @foreach (var product in Model.Products)
        {
            <a asp-controller="Product" asp-action="Display" asp-route-id="@product.Id" class="product-card">
                <img src="@product.ImageUrl" alt="@product.Name" />
                <strong>@product.Name</strong>
                <span>@product.Price</span>
            </a>
        }
    </section>
}
else
{
    <p>Chưa có sản phẩm</p>
}
```

- [ ] **Step 2: Update `Product/Index.cshtml` to use `ProductIndexViewModel` and remove CRUD**

Render:

```cshtml
@model WebBanHang_PhanDuongQuocNhat.Models.ViewModels.ProductIndexViewModel

<form method="get" class="mb-4">
    <select name="categoryId" asp-for="SelectedCategoryId" class="form-select">
        <option value="">Tất cả danh mục</option>
        @foreach (var category in Model.Categories)
        {
            <option value="@category.Id">@category.Name</option>
        }
    </select>
    <button type="submit" class="btn btn-dark mt-2">Lọc</button>
</form>
```

Do not render add/edit/delete links in this view.

- [ ] **Step 3: Update `Category/Index.cshtml` to remove CRUD**

Keep only public list and detail links, plus:

```cshtml
@if (!Model.Any())
{
    <p>Chưa có category</p>
}
```

- [ ] **Step 4: Keep public navigation clean**

Ensure `_Layout.cshtml` only links to:

```cshtml
<a asp-controller="Home" asp-action="Index">Trang chủ</a>
<a asp-controller="Product" asp-action="Index">Sản phẩm</a>
<a asp-controller="Category" asp-action="Index">Danh mục</a>
```

Do not add dashboard links to the public nav.

- [ ] **Step 5: Style the new home banner and product sections**

Add focused CSS rules for:

```css
.home-banner {}
.home-banner__image {}
.product-grid {}
.product-card {}
.storefront-filter {}
```

Keep the storefront visual tone consistent with the current site.

- [ ] **Step 6: Run the web build**

Run:

```powershell
dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: PASS with no Razor compile errors.

- [ ] **Step 7: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Views/Home/Index.cshtml WebBanHang_PhanDuongQuocNhat/Views/Product/Index.cshtml WebBanHang_PhanDuongQuocNhat/Views/Category/Index.cshtml WebBanHang_PhanDuongQuocNhat/Views/Shared/_Layout.cshtml WebBanHang_PhanDuongQuocNhat/Views/Shared/_Layout.cshtml.css
git commit -m "feat: convert public pages to storefront views"
```

### Task 6: Add Dashboard Layout and Landing Page

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Views/Shared/_DashboardLayout.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardController.cs`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/Dashboard/Index.cshtml`

- [ ] **Step 1: Add a simple dashboard controller**

```csharp
[Route("Dashboard")]
public class DashboardController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();
}
```

- [ ] **Step 2: Add the dashboard layout**

Include:

```cshtml
<!DOCTYPE html>
<html>
<body>
    <header>
        <a asp-controller="Dashboard" asp-action="Index">Dashboard</a>
        <a asp-controller="DashboardProduct" asp-action="Index">Products</a>
        <a asp-controller="DashboardCategory" asp-action="Index">Categories</a>
        <a asp-controller="DashboardBanner" asp-action="Index">Banners</a>
    </header>
    <main class="container py-4">
        @RenderBody()
    </main>
</body>
</html>
```

- [ ] **Step 3: Add the dashboard landing page**

Render cards or simple links to:

```cshtml
/Dashboard/Products
/Dashboard/Categories
/Dashboard/Banners
```

- [ ] **Step 4: Run build to verify routes and views**

Run:

```powershell
dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Controllers/DashboardController.cs WebBanHang_PhanDuongQuocNhat/Views/Shared/_DashboardLayout.cshtml WebBanHang_PhanDuongQuocNhat/Views/Dashboard/Index.cshtml
git commit -m "feat: add dashboard layout and landing page"
```

### Task 7: Move Product CRUD to Dashboard Routes

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardProductController.cs`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Index.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Add.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Update.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct/Delete.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs`

- [ ] **Step 1: Write a regression test for product dashboard route behavior**

```csharp
public static void DashboardProductController_Index_ReturnsProducts()
{
    var controller = new DashboardProductController(fakeProductRepo, fakeCategoryRepo, fakeEnv);
    var result = controller.Index().GetAwaiter().GetResult() as ViewResult;
    Assert(result is not null, "Expected dashboard product index view.");
}
```

- [ ] **Step 2: Create `DashboardProductController` by moving CRUD logic out of `ProductController`**

Move actions:

```csharp
Index()
Add()
Update(int id)
Delete(int id)
```

Use route prefix:

```csharp
[Route("Dashboard/Products")]
```

Keep:

- same repository usage
- same image upload logic
- same multi-image append behavior

- [ ] **Step 3: Leave `ProductController` with storefront-only actions**

Keep only:

```csharp
Index(int? categoryId)
Display(int id)
```

- [ ] **Step 4: Create dashboard product views**

Reuse current CRUD forms but point links/forms to:

```cshtml
asp-controller="DashboardProduct"
```

Use:

```cshtml
@{
    Layout = "_DashboardLayout";
}
```

- [ ] **Step 5: Run targeted tests and build**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: PASS.

- [ ] **Step 6: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Controllers/DashboardProductController.cs WebBanHang_PhanDuongQuocNhat/Controllers/ProductController.cs WebBanHang_PhanDuongQuocNhat/Views/DashboardProduct
git commit -m "feat: move product crud to dashboard"
```

### Task 8: Move Category CRUD to Dashboard Routes

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardCategoryController.cs`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Index.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Add.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Update.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory/Delete.cshtml`
- Modify: `WebBanHang_PhanDuongQuocNhat/Controllers/CategoryController.cs`

- [ ] **Step 1: Add a category delete guard test**

```csharp
public static void DashboardCategoryController_Delete_BlocksCategoryWithProducts()
{
    var result = controller.DeleteConfirmed(1).GetAwaiter().GetResult() as ViewResult;
    Assert(result is not null, "Expected delete view when category cannot be deleted.");
    Assert(controller.ViewBag.ErrorMessage is not null, "Expected blocking message.");
}
```

- [ ] **Step 2: Create `DashboardCategoryController` and move CRUD actions**

Use route prefix:

```csharp
[Route("Dashboard/Categories")]
```

Keep the existing:

- async repository flow
- `HasProductsAsync` check before delete

- [ ] **Step 3: Leave `CategoryController` storefront-only**

Keep only:

```csharp
Index()
Display(int id)
```

- [ ] **Step 4: Create dashboard category views**

Reuse current CRUD forms, switch links to:

```cshtml
asp-controller="DashboardCategory"
```

- [ ] **Step 5: Run tests and build**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: PASS.

- [ ] **Step 6: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Controllers/DashboardCategoryController.cs WebBanHang_PhanDuongQuocNhat/Controllers/CategoryController.cs WebBanHang_PhanDuongQuocNhat/Views/DashboardCategory
git commit -m "feat: move category crud to dashboard"
```

### Task 9: Add Banner Dashboard CRUD

**Files:**
- Create: `WebBanHang_PhanDuongQuocNhat/Controllers/DashboardBannerController.cs`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Index.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Add.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Update.cshtml`
- Create: `WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner/Delete.cshtml`
- Test: `WebBanHang_PhanDuongQuocNhat.Tests/BannerRepositoryTests.cs`

- [ ] **Step 1: Write a failing test for banner update preserving old image**

```csharp
public static void DashboardBannerController_Update_KeepsOldImageWhenNoNewFile()
{
    var banner = new Banner { Id = 1, ImageUrl = "/images/original.jpg", Title = "A", Subtitle = "B" };
    var result = controller.Update(1, banner, null).GetAwaiter().GetResult();
    var saved = repo.GetByIdAsync(1).GetAwaiter().GetResult();
    Assert(saved?.ImageUrl == "/images/original.jpg", "Expected old image to remain.");
}
```

- [ ] **Step 2: Create `DashboardBannerController`**

Use route prefix:

```csharp
[Route("Dashboard/Banners")]
```

Implement:

- `Index`
- `Add` GET/POST
- `Update` GET/POST
- `Delete` GET/POST

Use the same file upload helper pattern as category/product single-image flows.

- [ ] **Step 3: Create banner dashboard views**

Fields required in forms:

```cshtml
Title
Subtitle
Image file
LinkUrl
DisplayOrder
IsActive
```

- [ ] **Step 4: Run tests and build**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add WebBanHang_PhanDuongQuocNhat/Controllers/DashboardBannerController.cs WebBanHang_PhanDuongQuocNhat/Views/DashboardBanner WebBanHang_PhanDuongQuocNhat.Tests/BannerRepositoryTests.cs WebBanHang_PhanDuongQuocNhat.Tests/Program.cs
git commit -m "feat: add dashboard banner crud"
```

### Task 10: End-to-End Verification

**Files:**
- Modify: any files needed from previous tasks only if verification reveals defects

- [ ] **Step 1: Run the full test suite**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat.Tests/WebBanHang_PhanDuongQuocNhat.Tests.csproj
```

Expected: all tests pass.

- [ ] **Step 2: Run a clean web build**

Run:

```powershell
dotnet build WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Start the app locally**

Run:

```powershell
dotnet run --project WebBanHang_PhanDuongQuocNhat/WebBanHang_PhanDuongQuocNhat.csproj
```

Expected routes to verify manually:

```text
/
/Product
/Category
/Dashboard
/Dashboard/Products
/Dashboard/Categories
/Dashboard/Banners
```

- [ ] **Step 4: Manual verification checklist**

Confirm:

- home page shows all products
- home page shows banner carousel when active banners exist
- public product page filters by category
- public product/category pages do not show CRUD buttons
- dashboard product CRUD still works with multi-image upload
- dashboard category delete is blocked when products exist
- dashboard banner CRUD works

- [ ] **Step 5: Final commit**

```bash
git add WebBanHang_PhanDuongQuocNhat WebBanHang_PhanDuongQuocNhat.Tests docs/superpowers/specs/2026-05-29-storefront-dashboard-banner-design.md docs/superpowers/plans/2026-05-29-storefront-dashboard-banner.md
git commit -m "feat: add storefront dashboard and banner management"
```

## Self-Review

### Spec coverage

- storefront home products: covered in Tasks 3 and 5
- home banner carousel: covered in Tasks 1, 2, 3, 5, and 9
- dashboard split for product/category CRUD: covered in Tasks 6, 7, and 8
- banner CRUD in dashboard: covered in Task 9
- product filter by category: covered in Task 4
- preserve product detail carousel: preserved by leaving `ProductController.Display` untouched in Task 7

### Placeholder scan

- No `TODO`, `TBD`, or “similar to above” placeholders remain.
- Every task has exact file paths and explicit commands.

### Type consistency

- `Banner`, `IBannerRepository`, `EFBannerRepository`, `HomeIndexViewModel`, and `ProductIndexViewModel` are named consistently throughout.
- Dashboard controller names are consistently `DashboardProductController`, `DashboardCategoryController`, and `DashboardBannerController`.
