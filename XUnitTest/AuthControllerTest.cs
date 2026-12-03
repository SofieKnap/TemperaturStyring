using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TemperaturStyring.Controllers;
using TemperaturStyring.Models;

namespace XUnitTest;

public class AuthControllerTest
{
    private const string Email = "us10-test@example.com";
    private const string Password = "US10-Test!42";

    [Fact]
    public async Task LoginWithCorrectCredentialsSignsUserIn()
    {
        // Arrange
        await using ServiceProvider services = CreateServices();
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        var (controller, context) = await CreateControllerWithTestUser(scope.ServiceProvider);

        // Act
        IActionResult result = await controller.Login(new LoginRequest(Email, Password));

        // Assert
        Assert.IsType<OkResult>(result);
        Assert.True(context.Response.Headers.ContainsKey("Set-Cookie"));
    }

    [Fact]
    public async Task LoginWithIncorrectPasswordReturnsError()
    {
        // Arrange
        await using ServiceProvider services = CreateServices();
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        var (controller, context) = await CreateControllerWithTestUser(scope.ServiceProvider);

        // Act
        IActionResult result = await controller.Login(new LoginRequest(Email, "WrongPassword!42"));

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal("Invalid email or password.", unauthorized.Value);
        Assert.False(context.Response.Headers.ContainsKey("Set-Cookie"));
    }

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection().UseEphemeralDataProtectionProvider();
        services.AddDbContext<ThermometerDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 8;
        }).AddEntityFrameworkStores<ThermometerDbContext>();

        return services.BuildServiceProvider();
    }

    private static async Task<(AuthController Controller, HttpContext Context)>
        CreateControllerWithTestUser(IServiceProvider services)
    {
        var context = new DefaultHttpContext { RequestServices = services };
        context.Request.Scheme = "https";

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        IdentityResult result = await userManager.CreateAsync(
            new ApplicationUser { UserName = Email, Email = Email }, Password);
        Assert.True(result.Succeeded);

        var signInManager = services.GetRequiredService<SignInManager<ApplicationUser>>();
        signInManager.Context = context;
        return (new AuthController(signInManager, userManager), context);
    }
}
