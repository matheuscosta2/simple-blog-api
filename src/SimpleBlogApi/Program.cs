using Microsoft.EntityFrameworkCore;
using Serilog;
using SimpleBlogApi.Application.Configurations;
using SimpleBlogApi.Infrastructure.Contexts;
using SimpleBlogApi.v1.Configurations;
using SimpleBlogApi.v1.Middlewares;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddLogging(c => c.ClearProviders());
builder.Services.AddLoggingSerilog(new LoggerConfiguration());

builder.Services.AddCustomApiVersioning();
builder.Services.AddSwaggerConfig();

builder.Services.ResolveDependencies();

var app = builder.Build();

ApplyMigrations(app);

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();

static void ApplyMigrations(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();

    // Only relational providers support migrations; the in-memory provider
    // used by integration tests is created on demand instead.
    var providerName = db.Database.ProviderName ?? string.Empty;
    if (!providerName.Contains("SqlServer", StringComparison.OrdinalIgnoreCase))
        return;

    try
    {
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while migrating the database.");
        throw;
    }
}

// Exposed so the integration test host (WebApplicationFactory) can reference it.
public partial class Program { }
