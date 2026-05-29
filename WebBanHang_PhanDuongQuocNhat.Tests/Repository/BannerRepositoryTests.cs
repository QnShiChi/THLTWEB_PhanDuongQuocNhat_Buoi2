using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;
using WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Repository;

public class BannerRepositoryTests
{
    [Fact]
    public async Task AddAsync_Persists_And_GetActiveAsync_Filters_And_Orders()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var repository = new EFBannerRepository(context);

        await repository.AddAsync(new Banner
        {
            Title = "Hidden",
            Subtitle = "Off",
            ImageUrl = "/images/hidden.jpg",
            DisplayOrder = 2,
            IsActive = false
        });

        await repository.AddAsync(new Banner
        {
            Title = "First",
            Subtitle = "On",
            ImageUrl = "/images/first.jpg",
            DisplayOrder = 1,
            IsActive = true
        });

        var active = await repository.GetActiveAsync();

        Assert.Single(active);
        Assert.Equal("First", active[0].Title);
    }
}
