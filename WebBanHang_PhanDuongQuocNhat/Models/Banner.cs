using System.ComponentModel.DataAnnotations;

namespace WebBanHang_PhanDuongQuocNhat.Models
{
    public class Banner
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(200)]
        public string Subtitle { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string? LinkUrl { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
