using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CurrencyWorker.Cbr;

public sealed class CurrencySyncBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<CbrOptions> _options;
    private readonly ILogger<CurrencySyncBackgroundService> _logger;

    public CurrencySyncBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<CbrOptions> options,
        ILogger<CurrencySyncBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(Math.Max(1, _options.Value.IntervalMinutes));
        using var timer = new PeriodicTimer(interval);

        do
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var synchronizer = scope.ServiceProvider.GetRequiredService<CurrencyRateSynchronizer>();
                await synchronizer.SyncAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "CBR synchronization failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
