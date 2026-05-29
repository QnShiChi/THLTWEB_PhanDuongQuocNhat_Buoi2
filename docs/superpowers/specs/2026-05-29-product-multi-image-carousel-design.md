# Product Multi-Image Upload And Carousel Design

## Goal

Mo rong luong CRUD `Product` de ho tro upload nhieu hinh anh cho mot san pham, luu du lieu vao bang `ProductImages`, va hien thi carousel anh trong trang chi tiet san pham. Giu nguyen giao dien tong the hien tai, chi bo sung nhung thay doi can thiet cho upload nhieu anh va carousel.

## Confirmed Decisions

- `Product` van giu `ImageUrl` lam anh dai dien.
- `ProductImages` la noi luu bo suu tap nhieu anh cua san pham.
- `Product/Add` va `Product/Update` deu ho tro upload nhieu anh.
- Khi sua san pham:
  - giu toan bo anh cu
  - chi them anh moi
  - khong xoa anh cu trong scope nay
- Trang `Product/Display` phai hien thi carousel de luot xem nhieu anh.
- Neu du lieu cu chi co `ImageUrl` ma chua co `ProductImages`, trang chi tiet van phai hien thi dung.

## Existing Context

Project hien tai da co:

- `Product.ImageUrl` duoc dung lam anh chinh tren danh sach va chi tiet.
- `Product.Images` va bang `ProductImages` da ton tai trong model/database.
- `ProductController` hien chi nhan 1 `IFormFile? imageFile`.
- `Views/Product/Add.cshtml` va `Views/Product/Update.cshtml` hien chi co 1 input file.
- `EFProductRepository.GetByIdAsync()` hien moi load `Category`, chua load `Images`.
- `Views/Product/Display.cshtml` hien moi render 1 anh don tu `ImageUrl`.

## Recommended Approach

Giu `ImageUrl` lam anh dai dien va mo rong `ProductImages` lam gallery nhieu anh.

### Why this approach

- It ton trong data model va giao dien da co.
- `Index` va cac view khac khong can doi lon vi van doc `ImageUrl`.
- `ProductImages` duoc dung dung muc dich quan he 1-nhieu thay vi nhung du lieu nhieu anh vao 1 cot.
- Carousel co the dung du lieu gallery ma khong pha luong hien tai cua san pham cu.

### Alternatives considered

1. Bo `ImageUrl`, chi dung `ProductImages`  
   Sach hon ve mo hinh, nhung phai doi nhieu view/controller hon muc can thiet.

2. Luu danh sach anh trong mot cot chuoi/json  
   Nhanh o be mat, nhung khong hop voi schema quan he hien co va kho mo rong.

## Architecture

### Data model

`Product` se tiep tuc co:

- `ImageUrl` -> anh dai dien
- `Images` -> danh sach `ProductImage`

`ProductImage` giu nguyen:

- `Id`
- `Url`
- `ProductId`

Khong them metadata moi nhu thu tu, caption, hay xoa mem trong scope nay.

### Repository behavior

#### `EFProductRepository.GetAllAsync()`

- co the tiep tuc load `Category`
- khong can bat buoc load day du `Images` cho `Index`
- muc tieu la giu truy van gon cho danh sach

#### `EFProductRepository.GetByIdAsync()`

Phai load day du:

- `Category`
- `Images`

de `Product/Display` co du du lieu cho carousel va ten danh muc.

#### `EFProductRepository.AddAsync(Product product)`

- them `Product`
- them cac `ProductImage` lien quan neu da duoc gan vao `product.Images`
- save 1 lan qua EF

#### `EFProductRepository.UpdateAsync(Product product)`

- update cac field chinh cua `Product`
- append them `ProductImage` moi vao tap `Images` hien co
- khong xoa va khong ghi de anh cu

## Controller Design

### `ProductController.Add`

#### GET

- giu luong hien tai
- dropdown category van doc tu DB that

#### POST

- doi tu 1 file sang nhieu file, vi du `List<IFormFile>? imageFiles`
- loc bo cac file rong
- luu tat ca file vao `wwwroot/images`
- tao danh sach `ProductImage`
- neu co it nhat 1 anh:
  - gan file dau tien vao `product.ImageUrl`
  - gan toan bo danh sach vao `product.Images`
- neu khong co anh:
  - van cho tao san pham binh thuong

### `ProductController.Update`

#### GET

- load san pham tu DB that
- view can thay duoc thong tin co ban va co the upload them anh moi

#### POST

- nhan nhieu file moi
- doc san pham hien tai tu DB
- giu nguyen `ImageUrl` va `Images` cu neu khong co file moi
- neu co file moi:
  - luu them vao `wwwroot/images`
  - tao them `ProductImage` moi
  - append vao bo anh cu
  - neu san pham truoc do chua co `ImageUrl`, lay file moi dau tien lam anh dai dien

### `ProductController.Display`

- doc san pham qua repo voi `Category` + `Images`
- truyen du lieu cho view display
- `ViewBag.CategoryName` co the tiep tuc duoc giu neu khong muon doi shape view qua nhieu

## View Behavior

### `Views/Product/Add.cshtml`

- doi input file thanh nhieu file
- vi du:
  - `name="imageFiles"`
  - `multiple`
- label nen the hien ro la nhieu anh

### `Views/Product/Update.cshtml`

- doi input file thay anh don thanh them nhieu anh
- khong can UI xoa anh cu trong scope nay
- neu san pham da co `ImageUrl`, van co the hien anh dai dien hien tai

### `Views/Product/Display.cshtml`

- thay khoi anh don bang Bootstrap carousel
- nguon anh uu tien:
  1. `Model.Images` neu co phan tu
  2. fallback sang `Model.ImageUrl` neu gallery rong
  3. placeholder neu ca hai deu rong

Carousel rules:

- neu co >= 2 anh:
  - hien controls next/prev
  - hien indicators neu can
- neu chi co 1 anh:
  - van render an toan trong khu vuc carousel hoac mot khoi anh tuong thich
- slide dau tien la `active`
- `alt` text dung `Model.Name`

## File Handling

- Tat ca file anh moi duoc luu vao `wwwroot/images`
- Ten file dung GUID + extension goc de tranh trung
- DB chi luu duong dan tuong doi `/images/<file>`
- Scope nay khong bao gom:
  - xoa file anh vat ly khi xoa product
  - xoa anh cu khi update
  - sap xep lai thu tu anh

## Backward Compatibility

Du lieu cu co the roi vao mot trong hai truong hop:

1. Co `ImageUrl`, khong co `ProductImages`
2. Co ca `ImageUrl` va `ProductImages`

He thong phai xu ly duoc ca hai:

- `Index` van doc `ImageUrl` nhu cu
- `Display` fallback sang `ImageUrl` neu `Images` rong

Nho vay, du lieu cu khong can migration bo sung de hien thi dung.

## Error Handling

- Bo qua file upload rong
- Neu luu 1 file that bai, request do nen fail thay vi tao bo anh nua chung
- `id` khong ton tai trong `Update` hoac `Display`: tra `NotFound()`
- Neu category khong hop le, de validation hien co xu ly

## Testing Strategy

Can co bang chung o 3 muc:

1. Repository verification
   - `GetByIdAsync()` load duoc `Images`
   - `AddAsync()` luu duoc nhieu `ProductImage`
   - `UpdateAsync()` append them anh moi ma khong mat anh cu

2. Controller verification
   - `Add` voi nhieu file tao duoc `ImageUrl` + `Images`
   - `Update` voi nhieu file append dung
   - `Display` tra ve model co gallery

3. View/manual verification
   - `Add Product` upload nhieu anh
   - `Display` luot duoc qua carousel
   - san pham cu chi co `ImageUrl` van hien thi duoc

## Out Of Scope

- Xoa tung anh cu khi sua product
- Chon lai thu tu anh
- Dat anh dai dien thu cong tu gallery
- Cleanup file anh khong con su dung
- Bo sung metadata cho anh

## Success Criteria

- `Product/Add` ho tro upload nhieu anh
- `Product/Update` ho tro them nhieu anh moi vao bo anh cu
- `ProductImages` duoc luu dung trong DB
- `ImageUrl` van duoc giu lam anh dai dien
- `Product/Display` hien thi carousel khi co nhieu anh
- Du lieu cu chi co `ImageUrl` van hien thi dung
- Giao dien tong the duoc giu nguyen ngoai phan upload va carousel
