using System.ComponentModel.DataAnnotations;

namespace WebBanHang_PhanDuongQuocNhat.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        public List<Product>? Products { get; set; }
    }
}
