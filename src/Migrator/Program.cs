using CurrencyRates.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default is required.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

const int maxAttempts = 3;

for (var attempt = 1; attempt <= maxAttempts; attempt++)
{
    try
    {
        await dbContext.Database.MigrateAsync();
        logger.LogInformation("Database migrations applied successfully.");
        return 0;
    }
    catch (Exception exception) when (attempt < maxAttempts)
    {
        logger.LogWarning(
            exception,
            "Migration attempt {Attempt}/{MaxAttempts} failed. Retrying in 5 seconds.",
            attempt,
            maxAttempts);

        await Task.Delay(TimeSpan.FromSeconds(5));
    }
    catch (Exception exception)
    {
        logger.LogError(exception, "Database migration failed.");
        return 1;
    }
}

return 1;
