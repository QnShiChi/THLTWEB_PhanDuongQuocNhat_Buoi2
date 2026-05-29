using Microsoft.AspNetCore.Mvc;
using Moq;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Models.ViewModels;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class ProductCategoryFilterTests
{
    [Fact]
    public async Task Index_Filters_By_Category()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetByCategoryIdAsync(1)).ReturnsAsync(new List<Product>
        {
            new() { Id = 1, Name = "Red Wine", CategoryId = 1, Price = 10 }
        });
        productRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Product>());

        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Category>
        {
            new() { Id = 1, Name = "Wine" },
            new() { Id = 2, Name = "Tea" }
        });

        var controller = new ProductController(productRepository.Object, categoryRepository.Object);

        var result = await controller.Index(1);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ProductIndexViewModel>(view.Model);
        Assert.Single(model.Products);
        Assert.Equal(1, model.SelectedCategoryId);
    }

    [Fact]
    public async Task Index_Normalizes_Invalid_Category_Filter()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Product>
        {
            new() { Id = 1, Name = "Red Wine", CategoryId = 1, Price = 10 }
        });

        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Category>
        {
            new() { Id = 1, Name = "Wine" }
        });

        var controller = new ProductController(productRepository.Object, categoryRepository.Object);

        var result = await controller.Index(999);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ProductIndexViewModel>(view.Model);
        Assert.Null(model.SelectedCategoryId);
        Assert.Single(model.Products);
    }
}
