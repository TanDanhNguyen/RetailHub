using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using RetailHub.Infrastructure.Persistence;

namespace RetailHub.IntegrationTests.Infrastructure;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove existing DbContext registration
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();

            // Register test database
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    "Server=localhost,14330;" +
                    "Database=RetailHubTestDb;" +
                    "User Id=sa;" +
                    "Password=RetailHub@2026_Sql;" +
                    "TrustServerCertificate=True;" +
                    "Encrypt=True;");
            });
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        Console.WriteLine(
            $"Integration Test Database: {dbContext.Database.GetConnectionString()}");

        dbContext.Database.Migrate();

        Console.WriteLine(
            $"Database: {dbContext.Database.GetDbConnection().Database}");

        return host;
    }
}