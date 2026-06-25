using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SimpleBlogApi.Infrastructure.Contexts;

namespace SimpleBlogApi.IntegrationTests.Infrastructure;

/// <summary>
/// Boots the real API in-process but swaps SQL Server for a unique
/// EF Core in-memory database, so the full HTTP pipeline can be exercised
/// without Docker or a real SQL Server instance.
/// </summary>
public class BlogApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"blog-tests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Required because DependencyResolver reads this on startup.
        Environment.SetEnvironmentVariable(
            "SQLSERVER_CONNECTION_STRING",
            "Server=test;Database=test;User Id=test;Password=test;");

        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<BlogDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<BlogDbContext>();

            // Give the in-memory provider its own internal service provider so
            // it never clashes with the SQL Server services registered by the app.
            var inMemoryServiceProvider = new ServiceCollection()
                .AddEntityFrameworkInMemoryDatabase()
                .BuildServiceProvider();

            services.AddDbContext<BlogDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName)
                       .UseInternalServiceProvider(inMemoryServiceProvider));
        });
    }
}
