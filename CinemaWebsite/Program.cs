using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CinemaWebsite.Data;
using CinemaWebsite.Models;
using CinemaWebsite.Services;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<CinemaWebsite.Localization.LocalizedIdentityErrors>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IScreeningService, ScreeningService>();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews(options =>
    options.ModelMetadataDetailsProviders.Add(new CinemaWebsite.Localization.ValidationMessages()))
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
    {
        // Identity's InputModel is nested; its resources belong to the page model.
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(type.DeclaringType ?? type);
    });
builder.Services.AddRazorPages();

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("mk")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    // A saved selection takes precedence over browser language and query strings.
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
    };
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await DatabaseSeeder.SeedAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRequestLocalization(app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<RequestLocalizationOptions>>().Value);

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "culture",
    pattern: "culture/{culture}",
    defaults: new { controller = "Home", action = "SetLanguage" });

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
    .WithStaticAssets();

app.Run();
