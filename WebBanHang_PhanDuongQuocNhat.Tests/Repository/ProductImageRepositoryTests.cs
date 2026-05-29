using Microsoft.EntityFrameworkCore;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;
using WebBanHang_PhanDuongQuocNhat.Tests.TestSupport;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Repository;

public class ProductImageRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_Loads_Product_Gallery()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var category = new Category { Name = "Phones" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = category.Id,
            ImageUrl = "/images/main.png",
            Images = new List<ProductImage>
            {
                new ProductImage { Url = "/images/main.png" },
                new ProductImage { Url = "/images/alt.png" }
            }
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();
        var productId = product.Id;
        context.ChangeTracker.Clear();

        var repository = new EFProductRepository(context);

        var saved = await repository.GetByIdAsync(productId);

        Assert.NotNull(saved);
        Assert.NotNull(saved!.Images);
        Assert.Equal(2, saved.Images!.Count);
    }

    [Fact]
    public async Task UpdateAsync_Persists_Appended_Product_Images()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var category = new Category { Name = "Laptops" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "XPS",
            Price = 1200,
            Description = "Ultrabook",
            CategoryId = category.Id,
            ImageUrl = "/images/original.png"
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();
        var productId = product.Id;

        context.ProductImages.Add(new ProductImage
        {
            ProductId = product.Id,
            Url = "/images/original.png"
        });
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new EFProductRepository(context);
        var loaded = await repository.GetByIdAsync(productId);
        Assert.NotNull(loaded);
        loaded!.Images = new List<ProductImage>
        {
            new ProductImage { ProductId = loaded.Id, Url = "/images/original.png" },
            new ProductImage { ProductId = loaded.Id, Url = "/images/new.png" }
        };

        await repository.UpdateAsync(loaded);
        context.ChangeTracker.Clear();

        var updated = await repository.GetByIdAsync(productId);
        Assert.NotNull(updated);
        Assert.NotNull(updated!.Images);
        Assert.Equal(2, updated.Images!.Count);
    }
}
