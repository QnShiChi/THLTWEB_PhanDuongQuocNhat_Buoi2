using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;
using WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Repository;

public class ProductRepositoryTests
{
    [Fact]
    public async Task AddAsync_Persists_Product_And_Category_Link()
    {
        await using var context = TestDbContextFactory.CreateContext();
        context.Categories.Add(new Category { Name = "Phones" });
        await context.SaveChangesAsync();

        var repository = new EFProductRepository(context);
        var product = new Product
        {
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = context.Categories.Single().Id
        };

        await repository.AddAsync(product);

        var saved = await repository.GetByIdAsync(product.Id);
        Assert.NotNull(saved);
        Assert.Equal("Pixel", saved.Name);
        Assert.NotNull(saved.Category);
        Assert.Equal("Phones", saved.Category!.Name);
    }

    [Fact]
    public async Task DeleteAsync_When_Product_Does_Not_Exist_Does_Not_Throw()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var repository = new EFProductRepository(context);

        await repository.DeleteAsync(999);
    }
}
