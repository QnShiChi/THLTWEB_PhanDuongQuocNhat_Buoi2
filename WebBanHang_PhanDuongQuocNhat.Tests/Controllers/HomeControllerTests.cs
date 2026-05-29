using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Models.ViewModels;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class HomeControllerTests
{
    [Fact]
    public async Task Index_Returns_ViewModel_With_Products_And_Banners()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Product>
        {
            new() { Id = 1, Name = "Product A", Price = 100, Description = "A" }
        });

        var bannerRepository = new Mock<IBannerRepository>();
        bannerRepository.Setup(r => r.GetActiveAsync()).ReturnsAsync(new List<Banner>
        {
            new() { Id = 1, Title = "Banner A", ImageUrl = "/images/banner.jpg", DisplayOrder = 1, IsActive = true }
        });

        var controller = new HomeController(
            NullLogger<HomeController>.Instance,
            productRepository.Object,
            bannerRepository.Object);

        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<HomeIndexViewModel>(view.Model);
        Assert.Single(model.Products);
        Assert.Single(model.Banners);
    }
}
