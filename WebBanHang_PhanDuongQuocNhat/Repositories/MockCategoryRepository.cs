using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categoryList;

        public MockCategoryRepository()
        {
            _categoryList = new List<Category>
            {
                new Category { Id = 1, Name = "Laptop" },
                new Category { Id = 2, Name = "Desktop" },
            };
        }

        public Task<IEnumerable<Category>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Category>>(_categoryList);
        }

        public Task<Category?> GetByIdAsync(int id)
        {
            return Task.FromResult(_categoryList.FirstOrDefault(c => c.Id == id));
        }

        public Task AddAsync(Category category)
        {
            category.Id = _categoryList.Any() ? _categoryList.Max(c => c.Id) + 1 : 1;
            _categoryList.Add(category);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Category category)
        {
            var index = _categoryList.FindIndex(c => c.Id == category.Id);
            if (index != -1)
            {
                _categoryList[index] = category;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var category = _categoryList.FirstOrDefault(c => c.Id == id);
            if (category != null)
            {
                _categoryList.Remove(category);
            }

            return Task.CompletedTask;
        }

        public Task<bool> HasProductsAsync(int categoryId)
        {
            return Task.FromResult(false);
        }
    }
}
