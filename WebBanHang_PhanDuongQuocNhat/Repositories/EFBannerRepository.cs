using Microsoft.EntityFrameworkCore;
using WebBanHang_PhanDuongQuocNhat.Models;

namespace WebBanHang_PhanDuongQuocNhat.Repositories
{
    public class EFBannerRepository : IBannerRepository
    {
        private readonly ApplicationDbContext _context;

        public EFBannerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<List<Banner>> GetAllAsync()
        {
            return _context.Banners
                .OrderBy(b => b.DisplayOrder)
                .ThenBy(b => b.Id)
                .ToListAsync();
        }

        public Task<List<Banner>> GetActiveAsync()
        {
            return _context.Banners
                .Where(b => b.IsActive)
                .OrderBy(b => b.DisplayOrder)
                .ThenBy(b => b.Id)
                .ToListAsync();
        }

        public Task<Banner?> GetByIdAsync(int id)
        {
            return _context.Banners.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Banner banner)
        {
            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Banner banner)
        {
            _context.Banners.Update(banner);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner is null)
            {
                return;
            }

            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync();
        }
    }
}
