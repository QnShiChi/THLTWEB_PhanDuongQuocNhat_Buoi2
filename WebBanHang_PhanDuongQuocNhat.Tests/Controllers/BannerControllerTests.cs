using Microsoft.AspNetCore.Hosting;
using Moq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text;
using WebBanHang_PhanDuongQuocNhat.Controllers;
using WebBanHang_PhanDuongQuocNhat.Models;
using WebBanHang_PhanDuongQuocNhat.Repositories;

namespace WebBanHang_PhanDuongQuocNhat.Tests.Controllers;

public class BannerControllerTests
{
    [Fact]
    public void Banner_Model_Does_Not_Require_ImageUrl_During_Form_Post_Before_Upload_Save()
    {
        var banner = new Banner
        {
            Title = "Banner",
            Subtitle = "Subtitle",
            ImageUrl = string.Empty,
            DisplayOrder = 1,
            IsActive = true
        };

        var validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        var isValid = Validator.TryValidateObject(
            banner,
            new ValidationContext(banner),
            validationResults,
            validateAllProperties: true);

        Assert.True(isValid);
        Assert.DoesNotContain(validationResults, result => result.MemberNames.Contains(nameof(Banner.ImageUrl)));
    }

    [Fact]
    public async Task Add_With_ImageFile_Redirects_And_Sets_ImageUrl()
    {
        var repository = new Mock<IBannerRepository>();
        Banner? captured = null;
        repository.Setup(r => r.AddAsync(It.IsAny<Banner>()))
            .Callback<Banner>(banner => captured = banner)
            .Returns(Task.CompletedTask);

        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(e => e.WebRootPath).Returns(Path.GetTempPath());
        environment.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

        var controller = new DashboardBannerController(repository.Object, environment.Object);

        var result = await controller.Add(new Banner
        {
            Title = "Banner",
            Subtitle = "Subtitle",
            LinkUrl = "https://example.com",
            DisplayOrder = 1,
            IsActive = true
        }, BuildFile("banner.jpg"));

        Assert.IsType<RedirectToActionResult>(result);
        Assert.NotNull(captured);
        Assert.False(string.IsNullOrWhiteSpace(captured!.ImageUrl));
    }

    [Fact]
    public async Task Update_Without_New_Image_Keeps_Existing_Image()
    {
        var repository = new Mock<IBannerRepository>();
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Banner
        {
            Id = 1,
            Title = "Banner",
            Subtitle = "Subtitle",
            ImageUrl = "/images/original.jpg",
            DisplayOrder = 1,
            IsActive = true
        });

        Banner? captured = null;
        repository.Setup(r => r.UpdateAsync(It.IsAny<Banner>()))
            .Callback<Banner>(banner => captured = banner)
            .Returns(Task.CompletedTask);

        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(e => e.WebRootPath).Returns(Path.GetTempPath());
        environment.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

        var controller = new DashboardBannerController(repository.Object, environment.Object);

        var result = await controller.Update(1, new Banner
        {
            Id = 1,
            Title = "Banner Updated",
            Subtitle = "Subtitle",
            ImageUrl = string.Empty,
            DisplayOrder = 2,
            IsActive = true
        }, null);

        Assert.NotNull(captured);
        Assert.Equal("/images/original.jpg", captured!.ImageUrl);
    }

    private static IFormFile BuildFile(string name)
    {
        var bytes = Encoding.UTF8.GetBytes("fake-image");
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "imageFile", name);
    }
}
