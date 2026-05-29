using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class ProductMultiImageControllerTests
{
    [Fact]
    public async Task Add_With_Multiple_Images_Sets_Main_Image_And_Gallery()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Category { Id = 1, Name = "Phones" } });

        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(e => e.WebRootPath).Returns(Path.GetTempPath());
        environment.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

        Product? captured = null;
        productRepository.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => captured = p)
            .Returns(Task.CompletedTask);

        var controller = new DashboardProductController(productRepository.Object, categoryRepository.Object, environment.Object);

        var files = new List<IFormFile>
        {
            BuildFile("main.jpg"),
            BuildFile("alt.jpg")
        };

        var result = await controller.Add(new Product
        {
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = 1
        }, files);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.NotNull(captured);
        Assert.False(string.IsNullOrWhiteSpace(captured!.ImageUrl));
        Assert.NotNull(captured.Images);
        Assert.Equal(2, captured.Images!.Count);
    }

    [Fact]
    public async Task Update_With_New_Images_Appends_To_Existing_Gallery()
    {
        var existing = new Product
        {
            Id = 10,
            Name = "Pixel",
            Price = 799,
            Description = "Android phone",
            CategoryId = 1,
            ImageUrl = "/images/original.jpg",
            Images = new List<ProductImage>
            {
                new ProductImage { Id = 1, ProductId = 10, Url = "/images/original.jpg" }
            }
        };

        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(existing);
        productRepository.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { new Category { Id = 1, Name = "Phones" } });

        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(e => e.WebRootPath).Returns(Path.GetTempPath());
        environment.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

        Product? captured = null;
        productRepository.Setup(r => r.UpdateAsync(It.IsAny<Product>()))
            .Callback<Product>(p => captured = p)
            .Returns(Task.CompletedTask);

        var controller = new DashboardProductController(productRepository.Object, categoryRepository.Object, environment.Object);

        var files = new List<IFormFile> { BuildFile("new.jpg") };

        var result = await controller.Update(10, new Product
        {
            Id = 10,
            Name = "Pixel 2",
            Price = 899,
            Description = "Updated",
            CategoryId = 1
        }, files);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.NotNull(captured);
        Assert.NotNull(captured!.Images);
        Assert.Equal(2, captured.Images!.Count);
    }

    private static IFormFile BuildFile(string name)
    {
        var bytes = Encoding.UTF8.GetBytes("fake-image");
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "imageFiles", name);
    }
}
