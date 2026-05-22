# Product Image And Detail Design

**Goal**

Bo sung upload anh san pham vao `wwwroot/images`, hien thi anh trong trang chi tiet san pham, va them loi vao trang `Add Product` de thao tac nhanh hon.

**Scope**

- Mo rong `Product` de luu duong dan anh.
- Cap nhat form `Add` de nhan file upload.
- Luu file upload vao `wwwroot/images`.
- Hien thi day du thong tin san pham trong trang `Display`.
- Them nut dieu huong den route `Add` trong khu vuc Product.

**Architecture**

Project hien tai dung ASP.NET Core MVC voi mock repository luu du lieu trong bo nho. Thay doi se giu nguyen cau truc do:

- `Product` luu mot truong chuoi `ImageUrl` cho duong dan anh tuong doi.
- `ProductController` xu ly `IFormFile`, tao ten file an toan, luu vao `wwwroot/images`, va gan lai vao `product.ImageUrl`.
- View `Add` gui form voi `multipart/form-data`.
- View `Display` doc `ImageUrl` de render anh neu co.

**Data Flow**

1. Nguoi dung mo `Product/Add`.
2. Form nhap thong tin va chon 1 anh.
3. `ProductController.Add` kiem tra model va file.
4. File duoc luu vao `wwwroot/images`.
5. `product.ImageUrl` duoc gan gia tri dang `/images/<file>`.
6. Repository them san pham vao danh sach mock.
7. `Display` va `Index` co the dung duong dan nay de hien thi anh hoac link chi tiet.

**Error Handling**

- Neu model khong hop le, tra ve form va giu lai danh sach category.
- Neu khong co anh, van cho phep tao san pham.
- Neu folder `wwwroot/images` chua ton tai, controller tao folder truoc khi luu.

**Testing / Verification**

- `dotnet build` phai thanh cong.
- Chay ung dung, tao mot san pham co anh.
- Mo trang chi tiet san pham va xac nhan anh hien thi tu `wwwroot/images`.

**Notes**

- Scope nay khong them upload nhieu anh.
- Scope nay khong thay doi repository thanh database.
