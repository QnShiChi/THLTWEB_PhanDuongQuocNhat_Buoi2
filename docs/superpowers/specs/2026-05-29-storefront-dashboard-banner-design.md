# Storefront, Dashboard, and Banner Design

## Overview

This change splits the application into two clear surfaces:

- a public storefront for browsing products and categories
- a dashboard surface for CRUD operations on products, categories, and banners

The storefront keeps the current shopping-oriented look and removes management actions. The dashboard gets a separate layout and URLs so later authentication can be added without redesigning page structure.

## Goals

- Show all products on the home page.
- Add a home page banner carousel backed by database data.
- Move CRUD for products and categories out of public pages into a dashboard area.
- Add banner CRUD in the dashboard.
- Add category filtering on the public product listing page.
- Keep existing product detail behavior, including multi-image carousel.

## Non-Goals

- No authentication or authorization in this change.
- No drag-and-drop banner ordering.
- No product search or advanced filtering beyond category.
- No removal of old image files from disk.

## Information Architecture

### Public storefront

- `/`
  - home page with banner carousel and full product list
- `/Product`
  - public product catalog
  - category filter only
  - no CRUD buttons
- `/Product/Display/{id}`
  - product detail with image carousel
- `/Category`
  - public category listing
  - no CRUD buttons
- `/Category/Display/{id}`
  - optional detail page remains available

### Dashboard

- `/Dashboard`
  - lightweight dashboard landing page with links to management sections
- `/Dashboard/Products`
  - product management list
- `/Dashboard/Products/Add`
- `/Dashboard/Products/Update/{id}`
- `/Dashboard/Products/Delete/{id}`
- `/Dashboard/Categories`
  - category management list
- `/Dashboard/Categories/Add`
- `/Dashboard/Categories/Update/{id}`
- `/Dashboard/Categories/Delete/{id}`
- `/Dashboard/Banners`
  - banner management list
- `/Dashboard/Banners/Add`
- `/Dashboard/Banners/Update/{id}`
- `/Dashboard/Banners/Delete/{id}`

The dashboard is separated by route and layout only. It is not protected yet.

## Data Model

### Banner entity

Add a new `Banner` entity with these fields:

- `Id`
- `Title`
- `Subtitle`
- `ImageUrl`
- `LinkUrl` nullable
- `DisplayOrder`
- `IsActive`

This supports:

- carousel display on the home page
- manual ordering
- optional link targets
- soft on/off visibility without deletion

### Existing entities

- `Product` remains backed by database data and still uses:
  - `ImageUrl` as primary thumbnail
  - `ProductImages` as additional gallery images
- `Category` remains unchanged structurally

## Repository and Controller Design

### Banner repository

Add:

- `IBannerRepository`
- `EFBannerRepository`

Repository responsibilities:

- list all banners for dashboard
- list active banners ordered by `DisplayOrder` for storefront
- get banner by id
- add banner
- update banner
- delete banner

### Home controller

`HomeController.Index()` becomes data-backed and returns:

- active banners ordered by `DisplayOrder`
- all products ordered consistently for storefront display

It no longer renders a purely static landing page.

### Product controller

`ProductController` becomes storefront-only:

- `Index`
  - returns public product list
  - accepts optional `categoryId` query string filter
  - loads category options for filter UI
- `Display`
  - keeps current product detail carousel behavior

CRUD actions move out of this controller’s public surface for navigation purposes. If code reuse is needed internally, shared services or repository calls can still be reused, but public routing should point management actions to dashboard URLs.

### Category controller

`CategoryController` becomes storefront-only:

- `Index`
  - public category list
- `Display`
  - category detail if retained

CRUD actions move to dashboard URLs.

### Dashboard controller structure

Use a dashboard-specific controller structure that preserves existing code patterns and keeps concerns separated. This can be a single `DashboardController` with grouped actions or dedicated dashboard controllers per resource, as long as the routing surface is:

- `/Dashboard/Products*`
- `/Dashboard/Categories*`
- `/Dashboard/Banners*`

Recommended implementation: dedicated controllers for products, categories, and banners under a dashboard route prefix. This keeps files smaller and aligns with resource ownership.

## View and Layout Design

### Storefront layout

Keep the existing shopping-oriented layout and navigation:

- `Trang chủ`
- `Sản phẩm`
- `Danh mục`

Do not expose CRUD buttons here.

### Dashboard layout

Add a separate dashboard layout focused on management tasks:

- compact header
- links to product, category, and banner management
- simple table-and-form presentation

This layout should be utilitarian and not reuse storefront hero/marketing composition.

### Home page

`Home/Index` becomes a real storefront page:

- top section: banner carousel
- main section: full product list
- empty states:
  - if no banners, omit the carousel and keep the product list
  - if no products, show a clear empty state such as `Chưa có sản phẩm`

### Product listing page

`Product/Index` changes to:

- storefront product grid/list only
- category filter via `select`
- option for `Tất cả danh mục`
- no add/edit/delete controls

Filtering uses query string so links remain shareable and reload-safe.

### Category listing page

`Category/Index` changes to:

- storefront category list only
- no add/edit/delete controls
- empty state such as `Chưa có category` if needed

### Dashboard management pages

Existing CRUD views can be reused or adapted into dashboard-specific views. Priority is functional separation and consistent layout, not visual reinvention.

## Banner Carousel Behavior

### Home page carousel

- Render only active banners.
- Sort by `DisplayOrder`, then by `Id` as a stable tie-breaker if needed.
- Use Bootstrap carousel to match the current stack.
- Each slide shows:
  - banner image
  - title
  - subtitle if present
  - optional CTA link if `LinkUrl` is present

If there is only one active banner:

- render the banner without controls or indicators

If there are no active banners:

- render no banner section

### Banner image handling

- Banner creation requires an uploaded image.
- Banner update keeps the old image if no new file is uploaded.
- Images are stored under `wwwroot/images`
- Database stores the relative path only

## Product Filter Behavior

`Product/Index` supports filtering by category:

- no `categoryId` -> show all products
- valid `categoryId` -> show only products in that category
- invalid `categoryId` -> normalize to no filter and show all products

The controller must normalize invalid category ids before rendering so the UI shows `Tất cả danh mục` instead of a misleading selected category.

## CRUD Behavior in Dashboard

### Products

- keep existing DB-backed CRUD
- keep multi-image upload behavior
- keep product detail image gallery behavior
- management list stays in dashboard only

### Categories

- keep existing DB-backed CRUD
- deleting a category with existing products remains blocked
- show a clear validation or status message in dashboard delete flow

### Banners

- list banners in dashboard
- add banner
- update banner
- delete banner
- allow toggling `IsActive`
- allow editing `DisplayOrder`

## Error Handling

- product/category/banner not found -> `NotFound()`
- category deletion with related products -> blocked with user-facing message
- banner creation without image -> validation error
- empty storefront states should render cleanly, not as broken layout
- invalid upload inputs should preserve existing validation behavior

## Testing Strategy

Add or update tests to cover:

- `HomeController.Index()` returns banners and products
- active banners are ordered correctly
- `ProductController.Index()` filters by category
- public product and category views no longer depend on CRUD controls
- banner repository CRUD
- banner update keeps old image when no new image is uploaded
- category deletion remains blocked when products exist
- build succeeds
- migration for `Banner` applies successfully

## Migration and Data Impact

- add EF migration for `Banner`
- update database schema
- no seed data required
- existing products, categories, and product images remain intact

## Implementation Notes

- Prefer reusing existing repository and upload patterns.
- Keep storefront and dashboard views separate enough that later authentication does not require route or layout redesign.
- Do not leave management links on storefront pages after the dashboard split.
