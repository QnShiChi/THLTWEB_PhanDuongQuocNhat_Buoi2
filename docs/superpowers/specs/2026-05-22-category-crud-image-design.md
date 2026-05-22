# Category CRUD And Image Upload Design

**Goal**

Bo sung CRUD day du cho `Category` va cho phep tai 1 anh chinh tu may len, luu vao `wwwroot/images`, theo cung pattern dang dung cho `Product`.

**Scope**

- Mo rong model `Category` de luu duong dan anh.
- Mo rong `ICategoryRepository` va `MockCategoryRepository` de ho tro CRUD day du.
- Mo rong `CategoryController` de ho tro `Index`, `Display`, `Add`, `Update`, `Delete`.
- Tao cac Razor view cho luong CRUD cua `Category`.
- Dung chung thu muc `wwwroot/images` voi `Product`.

**Architecture**

Project hien tai dung ASP.NET Core MVC voi mock repository luu du lieu trong bo nho. Thay doi cho `Category` se giu nguyen kieu to chuc nay:

- `Category` co `ImageUrl` de luu duong dan anh dang `/images/<file>`.
- `MockCategoryRepository` giu danh sach category trong memory va cung cap cac thao tac CRUD.
- `CategoryController` nhan `IFormFile`, luu file vao `wwwroot/images`, va gan `ImageUrl` truoc khi goi repository.
- View `Category` dung form `multipart/form-data` de upload file.

**Data Flow**

1. Nguoi dung mo `Category/Add`.
2. Nhap ten category va chon anh.
3. `CategoryController.Add` kiem tra du lieu va file upload.
4. File duoc luu vao `wwwroot/images`.
5. `category.ImageUrl` duoc set theo duong dan tuong doi.
6. Repository them category vao danh sach mock.
7. `Index` va `Display` su dung `ImageUrl` de hien thi anh.

**Routes And Views**

- `Category/Index`: hien thi danh sach category, co nut `Add Category`
- `Category/Display/{id}`: hien thi ten va anh category
- `Category/Add`: tao moi category, co upload anh
- `Category/Update/{id}`: sua ten, cho phep thay anh
- `Category/Delete/{id}`: xac nhan xoa

**Error Handling**

- Neu model khong hop le, tra lai form voi validation message.
- Neu khong tai anh len, van cho phep tao hoac sua category.
- Neu `wwwroot/images` chua ton tai, controller tu tao thu muc.
- Neu `WebRootPath` null, dung fallback ve `ContentRootPath/wwwroot` giong luong `Product`.

**Testing / Verification**

- `dotnet build` phai thanh cong.
- Tao category moi co anh va xac nhan redirect ve `Category/Index`.
- Mo `Category/Display/{id}` va xac nhan hien thi dung ten va anh.
- Sua category va thay anh, xac nhan detail cap nhat dung.
- Xoa category va xac nhan danh sach khong con ban ghi do.

**Notes**

- Scope nay chi ho tro 1 anh chinh cho moi category.
- Scope nay khong doi sang database that.
- Scope nay giu mock repository de dong bo voi project hien tai.
