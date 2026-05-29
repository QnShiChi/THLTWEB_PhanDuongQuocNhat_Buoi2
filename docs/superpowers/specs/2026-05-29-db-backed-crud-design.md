# DB-Backed Product And Category CRUD Design

## Goal

Chuyen ung dung tu mock repository sang thao tac du lieu that tren SQL Server cho ca `Product` va `Category`, giu nguyen giao dien hien tai, khong seed du lieu mac dinh, va de database trong la trang thai hop le ban dau.

## Confirmed Decisions

- Bo hoan toan mock repository khoi runtime.
- Dung `ApplicationDbContext` + EF repositories lam source of truth duy nhat.
- Giu giao dien hien tai, chi sua nhung diem can thiet de tuong thich voi DB-backed CRUD.
- Khong seed du lieu. Nguoi dung se tu tao du lieu qua giao dien sau khi hoan tat.
- Neu danh sach `Product` rong, hien thi `Chưa có sản phẩm`.
- Neu danh sach `Category` rong, hien thi `Chưa có category`.
- Khi xoa `Category` dang co `Product` tham chieu, he thong phai chan xoa va bao loi ro rang.

## Existing Context

Project hien tai da co:

- `ApplicationDbContext` va migration tao bang `Products`, `Categories`, `ProductImages`.
- Ket noi SQL Server hoat dong va `database update` da chay thanh cong.
- `IProductRepository` va `ICategoryRepository` da duoc chuyen sang contract async.
- `EFProductRepository` da co ban nhap dau nhung chua chac chan an toan null/NotFound va chua duoc noi vao runtime.
- `EFCategoryRepository` moi chi la stub.
- `ProductController` va `CategoryController` van dang goi API repository kieu dong bo cu.
- `Program.cs` van can dang ky runtime bang EF repositories thay cho mock repositories.

## Recommended Approach

Giu repository pattern hien tai va chuyen runtime sang EF repositories hoan toan.

### Why this approach

- It ton trong cau truc project san co.
- Pham vi sua hiep, tap trung vao runtime data path thay vi doi kien truc.
- Cho phep controllers, views, va DbContext duoc dong bo tu tu ma khong can viet lai giao dien.
- De mo rong them validation va business rules cho DB-backed behavior.

### Alternatives considered

1. Inject truc tiep `ApplicationDbContext` vao controllers  
   Don gian hon tren ly thuyet, nhung doi boundary hien co va tang blast radius.

2. Giu mock va EF song song theo config  
   Khong phu hop voi muc tieu da chot la dung DB that hoan toan.

## Architecture

### Runtime registrations

`Program.cs` se:

- Giu `AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(...))`
- Dang ky:
  - `IProductRepository -> EFProductRepository`
  - `ICategoryRepository -> EFCategoryRepository`
- Khong dang ky `MockProductRepository` va `MockCategoryRepository` trong runtime nua

### Data access layer

#### `IProductRepository`

Se tiep tuc dung contract async hien tai:

- `Task<IEnumerable<Product>> GetAllAsync()`
- `Task<Product> GetByIdAsync(int id)`
- `Task AddAsync(Product product)`
- `Task UpdateAsync(Product product)`
- `Task DeleteAsync(int id)`

#### `ICategoryRepository`

Se tiep tuc dung contract async hien tai:

- `Task<IEnumerable<Category>> GetAllAsync()`
- `Task<Category> GetByIdAsync(int id)`
- `Task AddAsync(Category category)`
- `Task UpdateAsync(Category category)`
- `Task DeleteAsync(int id)`

#### `EFProductRepository`

Responsibilities:

- Doc danh sach san pham tu DB.
- Doc san pham theo `id`, kem du lieu `Category` khi can.
- Tao, sua, xoa san pham trong DB.
- Save thay doi qua `SaveChangesAsync`.

Design notes:

- `GetAllAsync()` se load san pham theo dang danh sach phu hop cho `Index`.
- `GetByIdAsync()` se load 1 san pham theo `id`, bao gom `Category` de `Display` hien thi ten danh muc dung du lieu that.
- `DeleteAsync()` phai kiem tra null truoc khi xoa de tranh `Remove(null)`.

#### `EFCategoryRepository`

Responsibilities:

- Hoan thien day du CRUD async cho `Category`.
- Cung cap co che kiem tra xem category co dang duoc `Product` nao su dung hay khong.

Additional requirement:

- Repository can co them mot helper ro rang cho business rule xoa category, vi du:
  - `Task<bool> HasProductsAsync(int categoryId)`

Neu can, helper nay co the duoc them vao `ICategoryRepository` de controller khong phai truy cap truc tiep `DbContext`.

## Controller Design

### `ProductController`

Controller se chuyen hoan toan sang `async/await`.

#### `Index`

- Goi `_productRepository.GetAllAsync()`
- Tra model cho view nhu hien tai
- Neu rong, view hien thi empty state `Chưa có sản phẩm`

#### `Add` GET

- Load categories tu DB that de do vao dropdown
- Neu chua co category nao, form van mo duoc, nhung nguoi dung se khong tao duoc product hop le neu category la bat buoc

#### `Add` POST

- Validate `ModelState`
- Neu co upload anh:
  - luu file vao `wwwroot/images`
  - set `product.ImageUrl`
- Goi `_productRepository.AddAsync(product)`
- Redirect ve `Index`

#### `Display`

- Goi `_productRepository.GetByIdAsync(id)`
- Neu khong ton tai, tra `NotFound()`
- Ten category duoc lay tu quan he DB that thay vi tim trong mock list

#### `Update` GET

- Goi `_productRepository.GetByIdAsync(id)`
- Load dropdown categories
- Neu khong ton tai, tra `NotFound()`

#### `Update` POST

- Validate `ModelState`
- Doc ban ghi hien tai tu DB de giu `ImageUrl` cu neu khong upload anh moi
- Neu co anh moi, luu file moi va cap nhat `ImageUrl`
- Goi `_productRepository.UpdateAsync(product)`
- Redirect ve `Index`

#### `Delete` GET

- Goi `_productRepository.GetByIdAsync(id)`
- Neu khong ton tai, tra `NotFound()`

#### `Delete` POST

- Goi `_productRepository.DeleteAsync(id)`
- Redirect ve `Index`

### `CategoryController`

Controller se chuyen hoan toan sang `async/await`.

#### `Index`

- Goi `_categoryRepository.GetAllAsync()`
- Neu rong, view hien thi `Chưa có category`

#### `Add` GET/POST

- Giữ luong upload anh hien tai
- Sau khi hop le, ghi category vao DB that qua `_categoryRepository.AddAsync(category)`

#### `Display`

- Goi `_categoryRepository.GetByIdAsync(id)`
- Neu khong ton tai, tra `NotFound()`

#### `Update` GET/POST

- Doc category hien tai tu DB
- Neu khong co anh moi, giu lai `ImageUrl` cu
- Goi `_categoryRepository.UpdateAsync(category)`

#### `Delete` GET

- Goi `_categoryRepository.GetByIdAsync(id)`
- Neu khong ton tai, tra `NotFound()`

#### `Delete` POST

- Kiem tra `HasProductsAsync(id)`
- Neu dang co san pham:
  - khong xoa
  - tra lai view delete cung thong bao loi de nguoi dung hieu vi sao khong xoa duoc
- Neu khong co san pham:
  - goi `_categoryRepository.DeleteAsync(id)`
  - redirect ve `Index`

## View Behavior

## `Views/Product/Index.cshtml`

- Giu layout card/grid hien tai
- Empty state se doi noi dung thanh:
  - heading: `Chưa có sản phẩm`
  - copy co the giu gon va khong can giong mock flow cu

## `Views/Category/Index.cshtml`

- Giu layout companion list hien tai
- Empty state se doi noi dung thanh:
  - heading: `Chưa có category`

## `Views/Product/Update.cshtml`

- Can dam bao dropdown `Category` duoc load lai khi GET va khi POST validation fail
- Neu view hien tai chua co hidden field cho `ImageUrl`, controller phai tu giu gia tri cu bang cach doc lai tu DB

## `Views/Category/Delete.cshtml`

- Can cho phep hien thi message validation/business rule khi category dang co product
- Khong doi layout tong the; chi chen khu vuc thong bao loi neu can

## File And Image Handling

- Tep anh tiep tuc duoc luu vao `wwwroot/images`
- DB chi luu duong dan tuong doi trong `ImageUrl`
- Khi update:
  - co anh moi -> cap nhat duong dan moi
  - khong co anh moi -> giu duong dan cu
- Scope nay khong bao gom cleanup file anh cu khi record bi sua/xoa

## Error Handling

- `id` khong ton tai trong `Display`, `Update`, `Delete`: tra `NotFound()`
- Category bi xoa trong luc nguoi dung dang sua product:
  - `ModelState` hoac repository path phai bao loi hop le, khong de app crash
- Xoa category dang co product:
  - khong xoa
  - hien thong bao nhu `Category đang có sản phẩm, không thể xóa`

## Testing Strategy

Implementation se can bang chung o 3 muc:

1. Repository verification
   - CRUD `Product` tren DB that
   - CRUD `Category` tren DB that
   - Kiem tra `HasProductsAsync`

2. Controller verification
   - `Index` tra empty state khi DB rong
   - `Add`/`Update`/`Delete` redirect dung khi thanh cong
   - `Category.Delete` bi chan khi category dang co product

3. End-to-end smoke verification
   - Tao category moi
   - Tao product moi gan vao category do
   - Sua product/category
   - Thu xoa category khi con product -> bi chan
   - Xoa product
   - Xoa category sau khi khong con product -> thanh cong

## Out Of Scope

- Seed du lieu mau
- Doi moi giao dien tong the
- Cleanup file anh cu trong `wwwroot/images`
- Refactor lon ngoai pham vi product/category CRUD
- Chuyen cac controller khac sang pattern moi ngoai pham vi yeu cau

## Success Criteria

- App khong con dung mock repositories trong runtime
- CRUD `Product` va `Category` ghi/đoc du lieu that tu SQL Server
- `Product/Index` hien `Chưa có sản phẩm` khi DB rong
- `Category/Index` hien `Chưa có category` khi DB rong
- Upload anh van hoat dong cho add/update
- Xoa category dang co product bi chan voi thong bao ro rang
- Giao dien tong the giu nguyen
