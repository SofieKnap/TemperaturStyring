using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TemperaturStyring.Models;
using TemperaturStyring.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ThermometerDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("lbstokholm_dk_db_skole")));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddEntityFrameworkStores<ThermometerDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Index.html";
    options.Cookie.Name = "TemperaturStyring.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.AddScoped<HeaterRepositoryDatabaseEF>();
builder.Services.AddScoped<WindowRepositoryDatabaseEF>();
builder.Services.AddScoped<RoomRepositoryDatabaseEF>();
builder.Services.AddHttpClient<IWeatherService, WeatherService>();
builder.Services.AddSingleton<NotificationHistory>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseDefaultFiles();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context =>
    {
        if (context.Context.Request.Path.Equals("/FrontPage.js", StringComparison.OrdinalIgnoreCase) ||
            context.Context.Request.Path.Equals("/Index.css", StringComparison.OrdinalIgnoreCase))
        {
            context.Context.Response.Headers.CacheControl = "no-cache";
        }
    }
});

app.UseAuthorization();

app.MapControllers();

app.Run();
