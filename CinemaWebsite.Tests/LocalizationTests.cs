using System.Globalization;
using CinemaWebsite.Areas.Identity.Pages.Account;
using CinemaWebsite.ViewModels;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace CinemaWebsite.Tests;

public class LocalizationTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("mk")]
    public void TranslationAssemblyCanBeLoaded(string culture)
    {
        var assembly = typeof(SharedResource).Assembly.GetSatelliteAssembly(CultureInfo.GetCultureInfo(culture));
        Assert.Contains($"CinemaWebsite.Resources.Views.Home.Index.{culture}.resources", assembly.GetManifestResourceNames());
    }

    private static ResourceManagerStringLocalizerFactory Factory() => new(
        Options.Create(new LocalizationOptions { ResourcesPath = "Resources" }),
        NullLoggerFactory.Instance);

    internal static IStringLocalizer<SharedResource> Messages() => new StringLocalizer<SharedResource>(Factory());

    [Theory]
    [InlineData("en", "Home", "Email", "Invalid login attempt.")]
    [InlineData("mk", "Почетна", "Емаил", "Неуспешна најава.")]
    public void ResourcesResolveForViewsModelsAndIdentity(string culture, string home, string email, string loginError)
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            var factory = Factory();
            var view = factory.Create("CinemaWebsite.Views.Home.Index", "CinemaWebsite");
            Assert.False(view["Home"].ResourceNotFound);
            Assert.Equal(home, view["Home"].Value);
            Assert.Equal(email, factory.Create(typeof(PaymentViewModel))["Email"].Value);
            Assert.Equal(loginError, factory.Create(typeof(LoginModel))["Invalid login attempt."].Value);
        }
        finally { CultureInfo.CurrentUICulture = previous; }
    }

    [Fact]
    public void MacedonianValidationPreservesFormatArguments()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("mk");
            var localizer = Factory().Create(typeof(RegisterModel));
            Assert.Equal("Полето Лозинка мора да содржи најмалку 6 и најмногу 100 знаци.",
                localizer["The {0} must be at least {2} and at max {1} characters long.", "Лозинка", 100, 6].Value);
        }
        finally { CultureInfo.CurrentUICulture = previous; }
    }
}
