using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Portfolio.Web.Data;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Tests;

public class ProjectServiceTests
{
    // A brand-new, empty database in memory for each test.
    private static AppDbContext CreateDatabase()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();   // creates the tables + seed data
        return db;
    }

    [Fact]
    public async Task SaveAsync_turns_the_slug_into_a_clean_url()
    {
        // Arrange
        using var db = CreateDatabase();
        var service = new ProjectService(db);
        var project = new Project
        {
            Title = "Test",
            Slug = "My Test Project!",
            Summary = "s",
            Body = "b",
            TechStack = "C#"
        };

        // Act
        await service.SaveAsync(project);

        // Assert
        var saved = await service.GetBySlugAsync("my-test-project");
        Assert.NotNull(saved);
        Assert.Equal("Test", saved.Title);
    }

    [Fact]
    public async Task GetFeaturedAsync_returns_the_seeded_project()
    {
        using var db = CreateDatabase();
        var service = new ProjectService(db);

        var featured = await service.GetFeaturedAsync(3);

        Assert.Single(featured);
        Assert.Equal("this-portfolio", featured[0].Slug);
    }
}
