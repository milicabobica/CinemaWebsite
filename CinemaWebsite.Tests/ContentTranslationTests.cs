using System.Globalization;
using CinemaWebsite.Data;
using CinemaWebsite.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CinemaWebsite.Tests;

public class ContentTranslationTests
{
    [Theory]
    [InlineData("en", "Food & Drinks")]
    [InlineData("mk", "Храна и пијалаци")]
    [InlineData("mk-MK", "Храна и пијалаци")]
    public void ContentFollowsUiCultureWithFallback(string culture, string expected)
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            var service = new Service { Name = "Food & Drinks", NameMk = "Храна и пијалаци" };
            Assert.Equal(expected, service.LocalizedName);
            Assert.Equal("Original", new News { Content = "Original", ContentMk = " " }.LocalizedContent);
            Assert.Equal("Original", new Movie { Description = "Original" }.LocalizedDescription);
        }
        finally { CultureInfo.CurrentUICulture = previous; }
    }

    [Fact]
    public async Task MigrationAndSeedingPreserveExistingContentAndManualTranslations()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection).Options);
        await context.Database.MigrateAsync();
        var service = new Service { Name = "Food & Drinks", Description = "Custom description" };
        var news = new News { Title = "Custom title", Summary = "Custom summary", Content = "Custom content", Author = "Author" };
        context.AddRange(service, news);
        await context.SaveChangesAsync();
        await SeedContentTranslations.ApplyAsync(context);
        Assert.Equal("Храна и пијалаци", service.NameMk);
        Assert.Null(service.DescriptionMk);
        Assert.Null(news.ContentMk);
        service.NameMk = "Рачно внесен превод";
        news.ContentMk = "Рачно внесена содржина";
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        await SeedContentTranslations.ApplyAsync(context);
        Assert.Equal("Рачно внесен превод", (await context.Services.SingleAsync()).NameMk);
        Assert.Equal("Рачно внесена содржина", (await context.News.SingleAsync()).ContentMk);
        Assert.Equal("Custom description", (await context.Services.SingleAsync()).Description);
    }
}
