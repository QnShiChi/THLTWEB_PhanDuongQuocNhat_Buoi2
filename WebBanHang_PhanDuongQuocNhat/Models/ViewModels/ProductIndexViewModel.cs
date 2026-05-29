namespace WebBanHang_PhanDuongQuocNhat.Models.ViewModels
{
    public class ProductIndexViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
    }
}
