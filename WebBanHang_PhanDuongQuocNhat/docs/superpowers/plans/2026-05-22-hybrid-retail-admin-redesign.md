# Hybrid Retail Admin Redesign Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Redesign the shared layout, home page, products index, and categories index into a cohesive hybrid retail/admin UI centered on a card-based products experience.

**Architecture:** Keep the backend and routing unchanged, and implement the redesign entirely in Razor views plus shared CSS. Consolidate the visual system in `wwwroot/css/site.css`, keep `_Layout.cshtml` responsible for the common shell, and let each page view own its semantic markup for hero, grid, and list sections.

**Tech Stack:** ASP.NET Core MVC (.NET 8), Razor views, Bootstrap base utilities, shared CSS in `wwwroot/css/site.css`

---

## File Structure

### Existing files to modify

- `Views/Shared/_Layout.cshtml`
  - Replace the default scaffold navbar/footer structure with the redesigned shell.
- `Views/Home/Index.cshtml`
  - Replace the default welcome block with the landing layout.
- `Views/Product/Index.cshtml`
  - Replace the table with the page header, utility row, empty state, and responsive product card grid.
- `Views/Category/Index.cshtml`
  - Replace the table with the page header, empty state, and compact card-list hybrid.
- `wwwroot/css/site.css`
  - Define the visual system, shared layout styles, responsive rules, cards, buttons, placeholders, and page-specific sections.

### Existing files to inspect but likely not modify

- `Models/Product.cs`
  - Confirms `Name`, `Price`, `Description`, `ImageUrl`, and `CategoryId`.
- `Models/Category.cs`
  - Confirms `Name` and `ImageUrl`.
- `Controllers/ProductController.cs`
  - Confirms `Index`, `Add`, `Display`, `Update`, `Delete` routes already exist.
- `Controllers/CategoryController.cs`
  - Confirms `Index`, `Add`, `Display`, `Update`, `Delete` routes already exist.
- `Program.cs`
  - Confirms MVC app structure and static file support.

### Constraints

- Do not add custom illustrated SVG assets.
- Do not add backend features such as search, filtering, sorting, or pagination.
- Do not redesign add/update/delete/display pages in this pass.
- This workspace is not currently a Git repository, so no commit steps are included.
- This project has no dedicated automated test project, so verification will use `dotnet build` plus manual browser checks.

## Task 1: Rebuild The Shared Layout Shell

**Files:**
- Modify: `Views/Shared/_Layout.cshtml`
- Modify: `wwwroot/css/site.css`
- Reference: `Views/Shared/_Layout.cshtml.css`

- [ ] **Step 1: Replace the default layout markup with a branded shell**

Update `Views/Shared/_Layout.cshtml` so the page structure becomes:

```cshtml
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - WebBanHang_PhanDuongQuocNhat</title>
    <link rel="stylesheet" href="~/lib/bootstrap/dist/css/bootstrap.min.css" />
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
    <link rel="stylesheet" href="~/WebBanHang_PhanDuongQuocNhat.styles.css" asp-append-version="true" />
</head>
<body class="site-shell">
    <header class="site-header">
        <nav class="navbar navbar-expand-lg site-nav">
            <div class="container site-container">
                <a class="site-brand" asp-area="" asp-controller="Home" asp-action="Index">
                    <span class="site-brand__eyebrow">Retail Admin</span>
                    <span class="site-brand__name">WebBanHang_PhanDuongQuocNhat</span>
                </a>

                <button class="navbar-toggler site-nav__toggler" type="button" data-bs-toggle="collapse" data-bs-target="#siteNav"
                        aria-controls="siteNav" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>

                <div class="collapse navbar-collapse" id="siteNav">
                    <ul class="navbar-nav ms-auto site-nav__links">
                        <li class="nav-item">
                            <a class="nav-link" asp-area="" asp-controller="Home" asp-action="Index">Home</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" asp-area="" asp-controller="Product" asp-action="Index">Products</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" asp-area="" asp-controller="Category" asp-action="Index">Categories</a>
                        </li>
                    </ul>
                </div>
            </div>
        </nav>
    </header>

    <main class="site-main">
        <div class="container site-container">
            @RenderBody()
        </div>
    </main>

    <footer class="site-footer">
        <div class="container site-container site-footer__content">
            <p class="site-footer__copy">&copy; 2026 - WebBanHang_PhanDuongQuocNhat</p>
            <a asp-area="" asp-controller="Home" asp-action="Privacy" class="site-footer__link">Privacy</a>
        </div>
    </footer>

    <script src="~/lib/jquery/dist/jquery.min.js"></script>
    <script src="~/lib/bootstrap/dist/js/bootstrap.bundle.min.js"></script>
    <script src="~/js/site.js" asp-append-version="true"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

- [ ] **Step 2: Add the shared shell CSS tokens and structure**

Add the base theme section near the top of `wwwroot/css/site.css`:

```css
:root {
  --page-bg: #f2f0eb;
  --surface-soft: #edebe9;
  --surface-card: #ffffff;
  --brand-deep: #1e3932;
  --brand-heading: #006241;
  --brand-accent: #00754a;
  --text-main: rgba(0, 0, 0, 0.87);
  --text-soft: rgba(0, 0, 0, 0.58);
  --danger-soft: #a63b32;
  --border-soft: rgba(30, 57, 50, 0.12);
  --shadow-soft: 0 0 0.5px rgba(0, 0, 0, 0.14), 0 10px 24px rgba(30, 57, 50, 0.08);
  --radius-card: 12px;
  --radius-pill: 999px;
  --container-max: 1200px;
  --space-1: 0.4rem;
  --space-2: 0.8rem;
  --space-3: 1.6rem;
  --space-4: 2.4rem;
  --space-5: 3.2rem;
  --space-6: 4rem;
}

html {
  font-size: 16px;
}

body.site-shell {
  margin: 0;
  min-height: 100vh;
  background: var(--page-bg);
  color: var(--text-main);
  font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
}
```

- [ ] **Step 3: Add header, main container, footer, and reusable button styles**

Extend `wwwroot/css/site.css` with:

```css
.site-container {
  max-width: var(--container-max);
}

.site-header {
  position: sticky;
  top: 0;
  z-index: 1000;
  background: rgba(242, 240, 235, 0.94);
  backdrop-filter: blur(10px);
  border-bottom: 1px solid rgba(30, 57, 50, 0.08);
}

.site-nav {
  min-height: 84px;
}

.site-brand {
  display: inline-flex;
  flex-direction: column;
  gap: 0.2rem;
  text-decoration: none;
}

.site-brand__eyebrow {
  font-size: 0.75rem;
  letter-spacing: 0.12em;
  text-transform: uppercase;
  color: var(--brand-accent);
}

.site-brand__name {
  font-size: 1.15rem;
  font-weight: 700;
  letter-spacing: -0.02em;
  color: var(--brand-deep);
}

.site-nav__links .nav-link {
  color: var(--text-main);
  font-weight: 600;
  padding: 0.75rem 1rem;
  border-radius: var(--radius-pill);
}

.site-nav__links .nav-link:hover,
.site-nav__links .nav-link:focus {
  color: var(--brand-heading);
  background: rgba(0, 117, 74, 0.08);
}

.site-main {
  padding: 2rem 0 4rem;
}

.site-footer {
  background: var(--brand-deep);
  color: rgba(255, 255, 255, 0.88);
  margin-top: 3rem;
}

.site-footer__content {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  padding: 1.5rem 0;
}

.site-footer__copy,
.site-footer__link {
  margin: 0;
  color: inherit;
  text-decoration: none;
}

.button-primary,
.button-secondary,
.button-danger,
.button-linkish {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  border-radius: var(--radius-pill);
  padding: 0.75rem 1.25rem;
  font-weight: 700;
  text-decoration: none;
  transition: transform 0.2s ease, box-shadow 0.2s ease, background-color 0.2s ease, color 0.2s ease;
}

.button-primary {
  background: var(--brand-accent);
  color: #fff;
  border: 1px solid var(--brand-accent);
}

.button-secondary {
  background: transparent;
  color: var(--brand-accent);
  border: 1px solid var(--brand-accent);
}

.button-danger {
  background: transparent;
  color: var(--danger-soft);
  border: 1px solid rgba(166, 59, 50, 0.2);
}

.button-linkish {
  padding-inline: 0;
  border: 0;
  color: var(--brand-heading);
}

.button-primary:hover,
.button-secondary:hover,
.button-danger:hover,
.button-linkish:hover {
  transform: scale(0.98);
}
```

- [ ] **Step 4: Add responsive layout rules for navigation and footer**

Add responsive rules:

```css
@media (max-width: 991.98px) {
  .site-nav {
    min-height: 72px;
  }

  .site-nav__links {
    padding-top: 1rem;
    gap: 0.25rem;
  }
}

@media (max-width: 767.98px) {
  .site-main {
    padding: 1.5rem 0 3rem;
  }

  .site-footer__content {
    flex-direction: column;
    align-items: flex-start;
  }
}
```

- [ ] **Step 5: Build the app to verify the shared shell compiles**

Run: `dotnet build`

Expected: `Build succeeded.`

## Task 2: Implement The Home Landing Page

**Files:**
- Modify: `Views/Home/Index.cshtml`
- Modify: `wwwroot/css/site.css`

- [ ] **Step 1: Replace the default home markup with the landing page structure**

Update `Views/Home/Index.cshtml` to:

```cshtml
@{
    ViewData["Title"] = "Home";
}

<section class="home-hero">
    <div class="home-hero__content">
        <p class="section-eyebrow">Warm retail experience</p>
        <h1>Manage products and categories through a cleaner, more refined storefront admin.</h1>
        <p class="home-hero__lead">
            Organize your catalog, review categories, and move through daily product management in a layout
            that feels polished without losing operational clarity.
        </p>
        <div class="home-hero__actions">
            <a asp-controller="Product" asp-action="Index" class="button-primary">Explore Products</a>
            <a asp-controller="Category" asp-action="Index" class="button-secondary">Browse Categories</a>
        </div>
    </div>

    <div class="home-hero__panel" aria-hidden="true">
        <div class="home-hero__metric">
            <span class="home-hero__metric-value">Hybrid</span>
            <span class="home-hero__metric-label">Retail + Admin</span>
        </div>
        <div class="home-hero__swatch-grid">
            <span></span>
            <span></span>
            <span></span>
            <span></span>
        </div>
    </div>
</section>

<section class="feature-grid">
    <article class="feature-card">
        <h2>Product management</h2>
        <p>Switch from flat lists to a clearer product overview with image-first cards and visible actions.</p>
    </article>
    <article class="feature-card">
        <h2>Category structure</h2>
        <p>Keep category maintenance compact and readable with a lighter but consistent companion layout.</p>
    </article>
    <article class="feature-card">
        <h2>Daily workflow</h2>
        <p>Use a warmer interface system that feels branded while keeping navigation and task flow familiar.</p>
    </article>
</section>

<section class="quick-entry">
    <div class="section-heading">
        <p class="section-eyebrow">Quick entry</p>
        <h2>Go straight to the pages that matter.</h2>
    </div>

    <div class="quick-entry__grid">
        <a asp-controller="Product" asp-action="Index" class="quick-entry__card">
            <span class="quick-entry__label">Primary focus</span>
            <strong>Products</strong>
            <p>Open the redesigned card-based management view.</p>
        </a>
        <a asp-controller="Category" asp-action="Index" class="quick-entry__card">
            <span class="quick-entry__label">Support view</span>
            <strong>Categories</strong>
            <p>Review category information in a compact companion layout.</p>
        </a>
    </div>
</section>
```

- [ ] **Step 2: Add the Home hero and section styles**

Append styles:

```css
.section-eyebrow {
  margin: 0 0 0.75rem;
  color: var(--brand-accent);
  font-size: 0.8rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.14em;
}

.home-hero {
  display: grid;
  grid-template-columns: minmax(0, 1.4fr) minmax(280px, 0.9fr);
  gap: 2rem;
  align-items: stretch;
  padding: 2rem 0 3rem;
}

.home-hero__content h1 {
  margin: 0;
  font-size: clamp(2.2rem, 5vw, 4rem);
  line-height: 1.05;
  letter-spacing: -0.03em;
  color: var(--brand-deep);
}

.home-hero__lead {
  max-width: 44rem;
  margin: 1.25rem 0 0;
  color: var(--text-soft);
  font-size: 1.05rem;
  line-height: 1.8;
}

.home-hero__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.875rem;
  margin-top: 1.75rem;
}

.home-hero__panel {
  display: grid;
  gap: 1rem;
  padding: 1.5rem;
  border-radius: 24px;
  background: linear-gradient(180deg, rgba(30, 57, 50, 0.98), rgba(43, 81, 72, 0.92));
  color: #fff;
  box-shadow: var(--shadow-soft);
}
```

- [ ] **Step 3: Add the Home panel, feature grid, and quick entry styles**

Continue in `wwwroot/css/site.css`:

```css
.home-hero__metric {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
}

.home-hero__metric-value {
  font-size: clamp(2rem, 4vw, 3rem);
  font-weight: 800;
  letter-spacing: -0.03em;
}

.home-hero__metric-label {
  color: rgba(255, 255, 255, 0.72);
}

.home-hero__swatch-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 0.75rem;
}

.home-hero__swatch-grid span:nth-child(1) { background: #006241; }
.home-hero__swatch-grid span:nth-child(2) { background: #00754a; }
.home-hero__swatch-grid span:nth-child(3) { background: #d4e9e2; }
.home-hero__swatch-grid span:nth-child(4) { background: #edebe9; }

.home-hero__swatch-grid span {
  min-height: 100px;
  border-radius: 18px;
  border: 1px solid rgba(255, 255, 255, 0.14);
}

.feature-grid,
.quick-entry__grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1.25rem;
}

.feature-card,
.quick-entry__card {
  background: var(--surface-card);
  border-radius: var(--radius-card);
  padding: 1.5rem;
  box-shadow: var(--shadow-soft);
  text-decoration: none;
  color: inherit;
}

.feature-card h2,
.section-heading h2 {
  color: var(--brand-deep);
}

.quick-entry {
  padding: 3rem 0 1rem;
}

.quick-entry__label {
  display: inline-block;
  margin-bottom: 0.75rem;
  font-size: 0.78rem;
  font-weight: 700;
  letter-spacing: 0.12em;
  text-transform: uppercase;
  color: var(--brand-accent);
}

.quick-entry__card strong {
  display: block;
  margin-bottom: 0.6rem;
  font-size: 1.35rem;
  color: var(--brand-deep);
}
```

- [ ] **Step 4: Add responsive rules for the home page**

Add:

```css
@media (max-width: 991.98px) {
  .home-hero,
  .feature-grid,
  .quick-entry__grid {
    grid-template-columns: 1fr;
  }
}
```

- [ ] **Step 5: Build to verify the home page markup compiles**

Run: `dotnet build`

Expected: `Build succeeded.`

## Task 3: Convert Products Index Into A Card Grid

**Files:**
- Modify: `Views/Product/Index.cshtml`
- Modify: `wwwroot/css/site.css`
- Reference: `Models/Product.cs`

- [ ] **Step 1: Replace the table markup with the redesigned page structure**

Update `Views/Product/Index.cshtml` to:

```cshtml
@model IEnumerable<Product>
@{
    ViewData["Title"] = "Products";
    var products = Model?.ToList() ?? new List<Product>();
}

<section class="page-intro">
    <div>
        <p class="section-eyebrow">Primary focus</p>
        <h1 class="page-title">Products</h1>
        <p class="page-intro__copy">
            Review product content, pricing, and descriptions in a more refined management view.
        </p>
    </div>
    <a asp-action="Add" class="button-primary">Add Product</a>
</section>

<section class="page-toolbar">
    <p class="page-toolbar__meta">@products.Count item(s) in catalog</p>
    <span class="page-toolbar__badge">Grid view</span>
</section>

@if (!products.Any())
{
    <section class="empty-state">
        <h2>No products yet</h2>
        <p>Add your first product to start building the catalog.</p>
        <a asp-action="Add" class="button-primary">Create Product</a>
    </section>
}
else
{
    <section class="product-grid">
        @foreach (var product in products)
        {
            <article class="product-card">
                @if (!string.IsNullOrWhiteSpace(product.ImageUrl))
                {
                    <img src="@product.ImageUrl" alt="@product.Name" class="product-card__image" />
                }
                else
                {
                    <div class="product-card__placeholder" aria-hidden="true">
                        <span>@product.Name.Substring(0, 1).ToUpperInvariant()</span>
                    </div>
                }

                <div class="product-card__body">
                    <div class="product-card__header">
                        <h2>@product.Name</h2>
                        <p class="product-card__price">@product.Price.ToString("C")</p>
                    </div>

                    <p class="product-card__description">
                        @(string.IsNullOrWhiteSpace(product.Description) ? "No description available for this product." : product.Description)
                    </p>
                </div>

                <div class="product-card__actions">
                    <a asp-action="Display" asp-route-id="@product.Id" class="button-linkish">View</a>
                    <a asp-action="Update" asp-route-id="@product.Id" class="button-secondary">Edit</a>
                    <a asp-action="Delete" asp-route-id="@product.Id" class="button-danger">Delete</a>
                </div>
            </article>
        }
    </section>
}
```

- [ ] **Step 2: Add shared page intro, toolbar, and empty state styles**

Append:

```css
.page-intro {
  display: flex;
  justify-content: space-between;
  align-items: end;
  gap: 1.5rem;
  padding: 1rem 0 1.25rem;
}

.page-title {
  margin: 0;
  color: var(--brand-deep);
  font-size: clamp(2rem, 4vw, 3rem);
  line-height: 1.08;
  letter-spacing: -0.03em;
}

.page-intro__copy,
.page-toolbar__meta,
.empty-state p {
  margin: 0.75rem 0 0;
  color: var(--text-soft);
}

.page-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  padding: 0 0 1.5rem;
}

.page-toolbar__badge {
  display: inline-flex;
  align-items: center;
  padding: 0.45rem 0.85rem;
  border-radius: var(--radius-pill);
  background: rgba(0, 117, 74, 0.08);
  color: var(--brand-heading);
  font-weight: 700;
}

.empty-state {
  display: grid;
  gap: 1rem;
  justify-items: start;
  padding: 2rem;
  background: var(--surface-card);
  border-radius: var(--radius-card);
  box-shadow: var(--shadow-soft);
}
```

- [ ] **Step 3: Add product grid, card, image, and action styles**

Continue in `wwwroot/css/site.css`:

```css
.product-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1.5rem;
}

.product-card {
  display: flex;
  flex-direction: column;
  min-height: 100%;
  overflow: hidden;
  border-radius: 20px;
  background: var(--surface-card);
  box-shadow: var(--shadow-soft);
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.product-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 0 0.5px rgba(0, 0, 0, 0.14), 0 16px 32px rgba(30, 57, 50, 0.12);
}

.product-card__image,
.product-card__placeholder {
  width: 100%;
  aspect-ratio: 4 / 3;
}

.product-card__image {
  object-fit: cover;
  background: var(--surface-soft);
}

.product-card__placeholder {
  display: grid;
  place-items: center;
  background: linear-gradient(135deg, rgba(0, 98, 65, 0.12), rgba(30, 57, 50, 0.2));
  color: var(--brand-deep);
}

.product-card__placeholder span {
  display: inline-grid;
  place-items: center;
  width: 72px;
  height: 72px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.9);
  font-size: 1.8rem;
  font-weight: 800;
}

.product-card__body {
  display: grid;
  gap: 1rem;
  padding: 1.35rem 1.35rem 1rem;
}

.product-card__header {
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  align-items: start;
}

.product-card__header h2 {
  margin: 0;
  font-size: 1.2rem;
  color: var(--brand-deep);
}

.product-card__price {
  margin: 0;
  color: var(--brand-heading);
  font-weight: 800;
  white-space: nowrap;
}

.product-card__description {
  margin: 0;
  color: var(--text-soft);
  line-height: 1.7;
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.product-card__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.75rem;
  align-items: center;
  margin-top: auto;
  padding: 1rem 1.35rem 1.35rem;
  border-top: 1px solid var(--border-soft);
}
```

- [ ] **Step 4: Add responsive rules for the product grid**

Add:

```css
@media (max-width: 1199.98px) {
  .product-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 767.98px) {
  .page-intro,
  .page-toolbar {
    flex-direction: column;
    align-items: flex-start;
  }

  .product-grid {
    grid-template-columns: 1fr;
  }
}
```

- [ ] **Step 5: Build and manually verify the products page**

Run: `dotnet build`

Expected: `Build succeeded.`

Manual browser checklist:

- Open `/Product/Index`
- Confirm cards render instead of a table
- Confirm missing-image products show a CSS placeholder, not a broken image icon
- Confirm `View`, `Edit`, and `Delete` remain visible on every card

## Task 4: Convert Categories Index Into A Compact Card List

**Files:**
- Modify: `Views/Category/Index.cshtml`
- Modify: `wwwroot/css/site.css`
- Reference: `Models/Category.cs`

- [ ] **Step 1: Replace the category table markup with the compact companion view**

Update `Views/Category/Index.cshtml` to:

```cshtml
@model IEnumerable<WebBanHang_PhanDuongQuocNhat.Models.Category>
@{
    ViewData["Title"] = "Categories";
    var categories = Model?.ToList() ?? new List<WebBanHang_PhanDuongQuocNhat.Models.Category>();
}

<section class="page-intro">
    <div>
        <p class="section-eyebrow">Support view</p>
        <h1 class="page-title">Categories</h1>
        <p class="page-intro__copy">
            Keep category information organized in a lighter companion layout that still matches the site system.
        </p>
    </div>
    <a asp-action="Add" class="button-primary">Add Category</a>
</section>

@if (!categories.Any())
{
    <section class="empty-state">
        <h2>No categories yet</h2>
        <p>Create your first category to structure the catalog.</p>
        <a asp-action="Add" class="button-primary">Create Category</a>
    </section>
}
else
{
    <section class="category-list">
        @foreach (var category in categories)
        {
            <article class="category-row">
                @if (!string.IsNullOrWhiteSpace(category.ImageUrl))
                {
                    <img src="@category.ImageUrl" alt="@category.Name" class="category-row__image" />
                }
                else
                {
                    <div class="category-row__placeholder" aria-hidden="true">
                        <span>@category.Name.Substring(0, 1).ToUpperInvariant()</span>
                    </div>
                }

                <div class="category-row__content">
                    <p class="category-row__label">Category #@category.Id</p>
                    <h2>@category.Name</h2>
                </div>

                <div class="category-row__actions">
                    <a asp-action="Display" asp-route-id="@category.Id" class="button-linkish">View</a>
                    <a asp-action="Update" asp-route-id="@category.Id" class="button-secondary">Edit</a>
                    <a asp-action="Delete" asp-route-id="@category.Id" class="button-danger">Delete</a>
                </div>
            </article>
        }
    </section>
}
```

- [ ] **Step 2: Add the category list styles**

Append:

```css
.category-list {
  display: grid;
  gap: 1rem;
}

.category-row {
  display: grid;
  grid-template-columns: 92px minmax(0, 1fr) auto;
  gap: 1rem;
  align-items: center;
  padding: 1rem;
  border-radius: 18px;
  background: var(--surface-card);
  box-shadow: var(--shadow-soft);
}

.category-row__image,
.category-row__placeholder {
  width: 92px;
  height: 92px;
  border-radius: 18px;
}

.category-row__image {
  object-fit: cover;
  background: var(--surface-soft);
}

.category-row__placeholder {
  display: grid;
  place-items: center;
  background: rgba(0, 98, 65, 0.1);
}

.category-row__placeholder span {
  display: inline-grid;
  place-items: center;
  width: 52px;
  height: 52px;
  border-radius: 50%;
  background: #fff;
  color: var(--brand-deep);
  font-weight: 800;
}

.category-row__label {
  margin: 0 0 0.35rem;
  color: var(--brand-accent);
  font-size: 0.8rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.1em;
}

.category-row__content h2 {
  margin: 0;
  color: var(--brand-deep);
}

.category-row__actions {
  display: flex;
  flex-wrap: wrap;
  justify-content: flex-end;
  gap: 0.75rem;
}
```

- [ ] **Step 3: Add responsive rules for the category rows**

Add:

```css
@media (max-width: 767.98px) {
  .category-row {
    grid-template-columns: 1fr;
  }

  .category-row__actions {
    justify-content: flex-start;
  }
}
```

- [ ] **Step 4: Build and manually verify the categories page**

Run: `dotnet build`

Expected: `Build succeeded.`

Manual browser checklist:

- Open `/Category/Index`
- Confirm the table is replaced with stacked rows/cards
- Confirm images and placeholders both look intentional
- Confirm actions remain obvious and easy to tap

## Task 5: Final QA And Cleanup

**Files:**
- Modify: `wwwroot/css/site.css`
- Modify: `Views/Shared/_Layout.cshtml`
- Modify: `Views/Home/Index.cshtml`
- Modify: `Views/Product/Index.cshtml`
- Modify: `Views/Category/Index.cshtml`

- [ ] **Step 1: Remove scaffold-era CSS that conflicts with the redesign**

Delete or overwrite old rules that no longer fit the new design, especially these blocks if still present in `wwwroot/css/site.css`:

```css
html {
  font-size: 14px;
}

body {
  margin-bottom: 60px;
}

.btn:focus, .btn:active:focus, .btn-link.nav-link:focus, .form-control:focus, .form-check-input:focus {
  box-shadow: 0 0 0 0.1rem white, 0 0 0 0.25rem #258cfb;
}
```

Replace focus styling with theme-aligned focus treatment where necessary:

```css
a:focus-visible,
button:focus-visible,
.nav-link:focus-visible {
  outline: 3px solid rgba(0, 117, 74, 0.28);
  outline-offset: 3px;
}
```

- [ ] **Step 2: Verify all four pages follow the same spacing and color system**

Manual checklist:

- `Home` hero uses warm cream + green hierarchy
- `Products` is the strongest visual page
- `Categories` feels related but lighter
- Header/footer match across all pages

- [ ] **Step 3: Run the final build**

Run: `dotnet build`

Expected: `Build succeeded.`

- [ ] **Step 4: Run the app for manual browser verification**

Run: `dotnet run`

Expected: ASP.NET Core starts locally and logs a listening URL such as:

```text
Now listening on: https://localhost:xxxx
```

Manual browser checklist:

- Visit `/`
- Visit `/Product/Index`
- Visit `/Category/Index`
- Resize to mobile, tablet, and desktop widths
- Confirm no custom SVG illustration assets were introduced in markup or styles
- Confirm all navigation and page action links still route correctly

## Self-Review

Spec coverage check:

- Shared shell redesign: covered by Task 1
- Home landing experience: covered by Task 2
- Product-centered card grid: covered by Task 3
- Category companion view: covered by Task 4
- Responsive behavior, placeholders, and no-SVG constraint: covered by Tasks 1 through 5

Placeholder scan:

- No `TODO`, `TBD`, or generic “implement later” language remains in execution steps

Type and route consistency:

- `Product` uses `Name`, `Price`, `Description`, and `ImageUrl` exactly as defined
- `Category` uses `Id`, `Name`, and `ImageUrl` exactly as defined
- `Add`, `Display`, `Update`, and `Delete` routes match the existing controllers
