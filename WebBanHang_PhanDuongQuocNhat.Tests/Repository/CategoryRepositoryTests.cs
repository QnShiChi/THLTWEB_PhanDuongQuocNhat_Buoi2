using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;
using WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Repository;

public class CategoryRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_Returns_Empty_When_No_Categories_Exist()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var repository = new EFCategoryRepository(context);

        var categories = await repository.GetAllAsync();

        Assert.Empty(categories);
    }

    [Fact]
    public async Task HasProductsAsync_Returns_True_When_Category_Is_In_Use()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var category = new Category { Name = "Laptops" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        context.Products.Add(new Product
        {
            Name = "XPS",
            Price = 1200,
            Description = "Ultrabook",
            CategoryId = category.Id
        });
        await context.SaveChangesAsync();

        var repository = new EFCategoryRepository(context);

        var result = await repository.HasProductsAsync(category.Id);

        Assert.True(result);
    }
}
