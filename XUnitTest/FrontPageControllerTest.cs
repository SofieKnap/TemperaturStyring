using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using TemperaturStyring.Controllers;

namespace XUnitTest;

public class FrontPageControllerTest
{
    [Fact]
    public void Index_ReturnsFrontPageHtmlFile()
    {
        const string webRootPath = @"C:\test\wwwroot";
        var controller = new FrontPageController(
            new TestWebHostEnvironment(webRootPath));

        var result = Assert.IsType<PhysicalFileResult>(controller.Index());

        Assert.Equal(
            Path.Combine(webRootPath, "FrontPage.html"),
            result.FileName);
        Assert.Equal("text/html", result.ContentType);
    }

    [Fact]
    public void RedirectToFrontPage_RedirectsToIndex()
    {
        var controller = new FrontPageController(
            new TestWebHostEnvironment(@"C:\test\wwwroot"));

        var result = Assert.IsType<RedirectToActionResult>(
            controller.RedirectToFrontPage());

        Assert.Equal(nameof(FrontPageController.Index), result.ActionName);
    }

    private sealed class TestWebHostEnvironment(string webRootPath)
        : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "XUnitTest";
        public string EnvironmentName { get; set; } = "Testing";
        public string WebRootPath { get; set; } = webRootPath;
        public string ContentRootPath { get; set; } = @"C:\test";
        public IFileProvider WebRootFileProvider { get; set; } =
            new NullFileProvider();
        public IFileProvider ContentRootFileProvider { get; set; } =
            new NullFileProvider();
    }
}