using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class CategoryControllerTests
{
    [Fact]
    public async Task Index_Returns_Empty_Model_When_No_Categories_Exist()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Category>());

        var controller = new CategoryController(repository.Object);

        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Category>>(view.Model);
        Assert.Empty(model);
    }

    [Fact]
    public async Task Dashboard_DeleteConfirmed_When_Category_Has_Products_Returns_View_With_Error()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Category { Id = 2, Name = "Laptops" });
        repository.Setup(r => r.HasProductsAsync(2)).ReturnsAsync(true);
        var environment = new Mock<IWebHostEnvironment>();

        var controller = new DashboardCategoryController(repository.Object, environment.Object);

        var result = await controller.DeleteConfirmed(2);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Delete", view.ViewName ?? "Delete");
        Assert.False(controller.ModelState.IsValid);
    }
}
