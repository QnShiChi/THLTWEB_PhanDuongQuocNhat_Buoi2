using Microsoft.AspNetCore.Mvc;
using Moq;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Models.ViewModels;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class ProductControllerTests
{
    [Fact]
    public async Task Index_Returns_View_With_Empty_Model()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Product>());

        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Category>());

        var controller = new ProductController(productRepository.Object, categoryRepository.Object);

        var result = await controller.Index(null);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ProductIndexViewModel>(view.Model);
        Assert.Empty(model.Products);
    }

    [Fact]
    public async Task Display_When_Product_Does_Not_Exist_Returns_NotFound()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Product?)null);

        var categoryRepository = new Mock<ICategoryRepository>();

        var controller = new ProductController(productRepository.Object, categoryRepository.Object);

        var result = await controller.Display(7);

        Assert.IsType<NotFoundResult>(result);
    }
}
