using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TemperaturStyring.Controllers;

[Authorize]
[Route("frontpage")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class FrontPageController : Controller
{
    private readonly IWebHostEnvironment environment;

    public FrontPageController(IWebHostEnvironment environment)
    {
        this.environment = environment;
    }

    [HttpGet]
    public IActionResult Index()
    {
        string filePath = Path.Combine(
            environment.WebRootPath!,
            "FrontPage.html");

        return PhysicalFile(filePath, "text/html");
    }

    [HttpGet("/FrontPage.html")]
    public IActionResult RedirectToFrontPage()
    {
        return RedirectToAction(nameof(Index));
    }
}
