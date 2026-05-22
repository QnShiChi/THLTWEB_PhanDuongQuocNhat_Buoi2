using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAllCategories();
        Category? GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
    }
}
